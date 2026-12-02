using HealthGear.Application.Administration;
using HealthGear.Application.Settings;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Адміністрування системи: налаштування, резервні копії, експорт та імпорт, обслуговування даних.
/// </summary>
[ApiController]
[Route("api/admin")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Manager)]
public class AdminController(
    ISystemSettingsService settingsService,
    IDatabaseBackupService backupService,
    IConfigurationTransferService configurationTransfer,
    IDataExportService dataExport,
    IMaintenanceService maintenance) : ControllerBase
{
    private const string CsvContentType = "text/csv";

    [HttpGet("settings")]
    [ProducesResponseType<SystemSettingsDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SystemSettingsDto>> GetSettings(CancellationToken cancellationToken)
    {
        return Ok(await settingsService.GetAsync(cancellationToken));
    }

    /// <summary>
    /// Змінює налаштування бізнес-логіки: автоматичне створення сервісних випадків,
    /// поріг втрати зв'язку та строк зберігання вимірювань.
    /// </summary>
    [HttpPut("settings")]
    [ProducesResponseType<SystemSettingsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SystemSettingsDto>> UpdateSettings(
        SystemSettingsDto request, CancellationToken cancellationToken)
    {
        return Ok(await settingsService.UpdateAsync(request, cancellationToken));
    }

    /// <summary>
    /// Історія повних резервних копій БД (новіші першими).
    /// </summary>
    [HttpGet("backups")]
    [ProducesResponseType<IReadOnlyList<BackupDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BackupDto>>> GetBackups(CancellationToken cancellationToken)
    {
        return Ok(await backupService.GetBackupsAsync(cancellationToken));
    }

    /// <summary>
    /// Створює повну резервну копію БД на сервері SQL Server.
    /// </summary>
    [HttpPost("backups")]
    [ProducesResponseType<BackupDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<BackupDto>> CreateBackup(CancellationToken cancellationToken)
    {
        var backup = await backupService.CreateBackupAsync(cancellationToken);
        return CreatedAtAction(nameof(GetBackups), null, backup);
    }

    /// <summary>
    /// Відновлює БД з резервної копії. Усі поточні підключення до БД буде розірвано,
    /// а дані після моменту створення копії — втрачено.
    /// </summary>
    /// <response code="204">БД відновлено.</response>
    /// <response code="404">Копію не знайдено в історії резервного копіювання.</response>
    [HttpPost("backups/{backupId:int}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreBackup(int backupId, CancellationToken cancellationToken)
    {
        await backupService.RestoreBackupAsync(backupId, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Експортує налаштування системи, довідники метрик і типів пристроїв та порогові правила в JSON.
    /// </summary>
    [HttpGet("configuration/export")]
    [ProducesResponseType<ConfigurationExportDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ConfigurationExportDto>> ExportConfiguration(CancellationToken cancellationToken)
    {
        return Ok(await configurationTransfer.ExportAsync(cancellationToken));
    }

    /// <summary>
    /// Імпортує налаштування та довідники, отримані з експорту: записи з тими самими
    /// кодами оновлюються, нові — створюються, наявні не видаляються.
    /// </summary>
    [HttpPost("configuration/import")]
    [ProducesResponseType<ImportResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImportResultDto>> ImportConfiguration(
        ConfigurationExportDto configuration, CancellationToken cancellationToken)
    {
        return Ok(await configurationTransfer.ImportAsync(configuration, cancellationToken));
    }

    /// <summary>
    /// Вивантажує вимірювання пристрою за період у файл CSV (UTF-8, десятковий роздільник — крапка).
    /// </summary>
    [HttpGet("export/measurements")]
    [Produces(CsvContentType)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, CsvContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportMeasurements(
        [FromQuery] MeasurementExportQuery query, CancellationToken cancellationToken)
    {
        var content = await dataExport.ExportMeasurementsCsvAsync(query, cancellationToken);
        return File(content, CsvContentType, $"measurements-device-{query.DeviceId}.csv");
    }

    /// <summary>
    /// Видаляє вимірювання, старші за строк зберігання з налаштувань системи.
    /// </summary>
    [HttpPost("maintenance/cleanup")]
    [ProducesResponseType<CleanupResultDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CleanupResultDto>> CleanupMeasurements(CancellationToken cancellationToken)
    {
        return Ok(await maintenance.DeleteExpiredMeasurementsAsync(cancellationToken));
    }
}
