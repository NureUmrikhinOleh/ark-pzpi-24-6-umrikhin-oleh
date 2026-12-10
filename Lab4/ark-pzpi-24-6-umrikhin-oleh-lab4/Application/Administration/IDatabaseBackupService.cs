namespace HealthGear.Application.Administration;

/// <summary>
/// Резервне копіювання та відновлення бази даних.
/// </summary>
public interface IDatabaseBackupService
{
    Task<BackupDto> CreateBackupAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<BackupDto>> GetBackupsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Відновлює БД з резервної копії, зареєстрованої в історії SQL Server.
    /// Відновлення дозволено лише з копій із цієї історії, а не з довільного шляху.
    /// </summary>
    Task RestoreBackupAsync(int backupId, CancellationToken cancellationToken);
}
