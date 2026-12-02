using HealthGear.Application.Administration;
using HealthGear.Application.Common.Exceptions;
using HealthGear.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HealthGear.Infrastructure.Administration;

/// <summary>
/// Резервне копіювання засобами MS SQL Server (BACKUP / RESTORE DATABASE).
/// Історія копій береться з системної БД msdb, тому сервер API не потребує доступу до файлів копій.
/// </summary>
public class SqlServerBackupService(
    AppDbContext context,
    IOptions<BackupOptions> options,
    TimeProvider timeProvider) : IDatabaseBackupService
{
    private const int BackupHistoryLimit = 50;


    private readonly BackupOptions _options = options.Value;

    public async Task<BackupDto> CreateBackupAsync(CancellationToken cancellationToken)
    {
        var databaseName = GetDatabaseName();
        var directory = _options.Directory ?? await GetDefaultBackupDirectoryAsync(cancellationToken);
        var timestamp = timeProvider.GetUtcNow().UtcDateTime.ToString("yyyyMMdd_HHmmss");
        var filePath = Path.Combine(directory, $"{databaseName}_{timestamp}.bak");
        var backupName = $"{databaseName} full backup {timestamp}";

        // Ім'я БД і шлях передаються як параметри: BACKUP приймає змінні замість літералів.
        await context.Database.ExecuteSqlAsync(
            $"BACKUP DATABASE {databaseName} TO DISK = {filePath} WITH INIT, NAME = {backupName}",
            cancellationToken);

        var backups = await GetBackupsAsync(cancellationToken);
        return backups.FirstOrDefault(b => string.Equals(b.FilePath, filePath, StringComparison.OrdinalIgnoreCase))
            ?? backups.First();
    }

    public async Task<IReadOnlyList<BackupDto>> GetBackupsAsync(CancellationToken cancellationToken)
    {
        var databaseName = GetDatabaseName();

        // Час у msdb зберігається за годинником сервера БД; зсув переводить його в UTC.
        var rows = await context.Database
            .SqlQuery<BackupHistoryRow>($"""
                SELECT TOP ({BackupHistoryLimit})
                    b.backup_set_id AS Id,
                    f.physical_device_name AS FilePath,
                    DATEADD(minute, DATEDIFF(minute, GETDATE(), GETUTCDATE()), b.backup_finish_date) AS FinishedAt,
                    CAST(b.backup_size AS bigint) AS SizeBytes
                FROM msdb.dbo.backupset AS b
                JOIN msdb.dbo.backupmediafamily AS f ON f.media_set_id = b.media_set_id
                WHERE b.database_name = {databaseName} AND b.type = 'D'
                ORDER BY b.backup_finish_date DESC
                """)
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new BackupDto(r.Id, r.FilePath, DateTime.SpecifyKind(r.FinishedAt, DateTimeKind.Utc), r.SizeBytes))
            .ToList();
    }

    public async Task RestoreBackupAsync(int backupId, CancellationToken cancellationToken)
    {
        var backup = (await GetBackupsAsync(cancellationToken)).FirstOrDefault(b => b.Id == backupId)
            ?? throw new NotFoundException($"Backup with id '{backupId}' was not found in the backup history.");

        var databaseName = GetDatabaseName();
        var quotedName = QuoteIdentifier(databaseName);

        // Під час відновлення БД не може мати інших підключень, тому команда виконується з master.
        var masterConnection = new SqlConnectionStringBuilder(context.Database.GetConnectionString())
        {
            InitialCatalog = "master",
            Pooling = false
        };

        await using var connection = new SqlConnection(masterConnection.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        try
        {
            await ExecuteAsync(connection, $"ALTER DATABASE {quotedName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", null, cancellationToken);
            await ExecuteAsync(connection, $"RESTORE DATABASE {quotedName} FROM DISK = @path WITH REPLACE;", backup.FilePath, cancellationToken);
        }
        finally
        {
            // Навіть після невдалого відновлення БД має повернутися в багатокористувацький режим.
            await ExecuteAsync(connection, $"ALTER DATABASE {quotedName} SET MULTI_USER;", null, CancellationToken.None);
            SqlConnection.ClearAllPools();
        }
    }

    private async Task ExecuteAsync(SqlConnection connection, string sql, string? path, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(sql, connection) { CommandTimeout = _options.RestoreTimeoutSeconds };
        if (path is not null)
        {
            command.Parameters.AddWithValue("@path", path);
        }

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<string> GetDefaultBackupDirectoryAsync(CancellationToken cancellationToken)
    {
        var directory = await context.Database
            .SqlQueryRaw<string>("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000)) AS Value")
            .SingleOrDefaultAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(directory)
            ? throw new InvalidOperationException("Backup directory is not configured and SQL Server has no default backup path.")
            : directory;
    }

    private string GetDatabaseName()
    {
        return context.Database.GetDbConnection().Database;
    }

    private static string QuoteIdentifier(string identifier)
    {
        return $"[{identifier.Replace("]", "]]")}]";
    }

    private sealed class BackupHistoryRow
    {
        public int Id { get; init; }

        public string FilePath { get; init; } = string.Empty;

        public DateTime FinishedAt { get; init; }

        public long SizeBytes { get; init; }
    }
}
