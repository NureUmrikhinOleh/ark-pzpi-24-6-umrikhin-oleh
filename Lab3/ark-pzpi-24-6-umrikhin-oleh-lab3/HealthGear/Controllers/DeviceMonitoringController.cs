using HealthGear.Application.Analytics;
using HealthGear.Application.Common.Models;
using HealthGear.Application.Monitoring;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Моніторинг пристрою: журнал подій, робочі режими та статистика.
/// Представник клієнта має доступ лише до пристроїв своєї компанії.
/// </summary>
[ApiController]
[Route("api/devices/{deviceId:int}")]
[Produces("application/json")]
public class DeviceMonitoringController(IDeviceEventService eventService, IAnalyticsService analyticsService)
    : ControllerBase
{
    /// <summary>
    /// Журнал подій пристрою: аномалії, втрата та відновлення зв'язку (новіші першими).
    /// </summary>
    [HttpGet("events")]
    [ProducesResponseType<PagedResult<DeviceEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<DeviceEventDto>>> GetEvents(
        int deviceId, [FromQuery] DeviceEventQuery query, CancellationToken cancellationToken)
    {
        return Ok(await eventService.GetEventsAsync(deviceId, query, cancellationToken));
    }

    /// <summary>
    /// Інтервали робочих режимів (Normal, Warning, Critical) за період.
    /// </summary>
    [HttpGet("mode-intervals")]
    [ProducesResponseType<IReadOnlyList<ModeIntervalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ModeIntervalDto>>> GetModeIntervals(
        int deviceId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken cancellationToken)
    {
        return Ok(await eventService.GetModeIntervalsAsync(deviceId, from, to, cancellationToken));
    }

    /// <summary>
    /// Статистика за період: мінімум, максимум, середнє, стандартне відхилення, медіана,
    /// 95-й процентиль, повнота даних і частки часу в робочих режимах.
    /// Значення наводяться в системі одиниць користувача, межі періоду — також у його часовому поясі.
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType<DeviceStatisticsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceStatisticsDto>> GetStatistics(
        int deviceId, [FromQuery] StatisticsQuery query, CancellationToken cancellationToken)
    {
        return Ok(await analyticsService.GetDeviceStatisticsAsync(deviceId, query, cancellationToken));
    }
}
