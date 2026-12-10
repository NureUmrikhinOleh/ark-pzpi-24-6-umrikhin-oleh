namespace HealthGear.Application.Administration;

/// <param name="Id">Ідентифікатор резервної копії в історії SQL Server (msdb).</param>
/// <param name="FilePath">Шлях до файлу копії на сервері БД.</param>
/// <param name="FinishedAt">Момент завершення резервного копіювання (UTC).</param>
/// <param name="SizeBytes">Розмір резервної копії в байтах.</param>
public record BackupDto(int Id, string FilePath, DateTime FinishedAt, long SizeBytes);
