using HealthGear.Application.Common.Models;
using HealthGear.Application.Measurements;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

[ApiController]
[Route("api/devices/{deviceId:int}/measurements")]
[Produces("application/json")]
public class MeasurementsController(IMeasurementService measurementService) : ControllerBase
{
    /// <summary>
    /// Повертає часовий ряд вимірювань пристрою за інтервал часу посторінково.
    /// </summary>
    /// <response code="200">Сторінка часового ряду.</response>
    /// <response code="400">Некоректні параметри (наприклад, from не раніше за to).</response>
    /// <response code="404">Пристрій не знайдено.</response>
    [HttpGet]
    [ProducesResponseType<PagedResult<MeasurementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<MeasurementDto>>> GetSeries(
        int deviceId, [FromQuery] MeasurementQuery query, CancellationToken cancellationToken)
    {
        return Ok(await measurementService.GetSeriesAsync(deviceId, query, cancellationToken));
    }
}
