namespace HealthGear.Infrastructure.Administration;

/// <summary>
/// Параметри резервного копіювання (розділ <c>Backup</c> конфігурації).
/// </summary>
public class BackupOptions
{
    public const string SectionName = "Backup";

    /// <summary>
    /// Каталог для файлів копій на сервері БД; служба SQL Server повинна мати до нього доступ на запис.
    /// Якщо не задано, використовується стандартний каталог резервних копій екземпляра SQL Server.
    /// </summary>
    public string? Directory { get; init; }

    /// <summary>Максимальна тривалість відновлення БД у секундах.</summary>
    public int RestoreTimeoutSeconds { get; init; } = 600;
}
