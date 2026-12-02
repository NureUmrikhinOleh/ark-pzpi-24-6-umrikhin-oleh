namespace HealthGear.Application.Administration;

/// <summary>
/// Експорт та імпорт налаштувань системи і довідників.
/// </summary>
public interface IConfigurationTransferService
{
    Task<ConfigurationExportDto> ExportAsync(CancellationToken cancellationToken);

    Task<ImportResultDto> ImportAsync(ConfigurationExportDto configuration, CancellationToken cancellationToken);
}
