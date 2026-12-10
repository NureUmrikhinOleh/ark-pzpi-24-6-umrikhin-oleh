namespace HealthGear.Application.Administration;

/// <summary>
/// Вивантаження даних системи у файли.
/// </summary>
public interface IDataExportService
{
    /// <summary>
    /// Формує CSV-файл (UTF-8) з вимірюваннями пристрою за період.
    /// </summary>
    Task<byte[]> ExportMeasurementsCsvAsync(MeasurementExportQuery query, CancellationToken cancellationToken);
}
