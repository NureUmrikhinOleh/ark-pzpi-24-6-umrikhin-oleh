using HealthGear.Application.Telemetry;
using HealthGear.Authentication;
using HealthGear.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Прийом даних від IoT-пристроїв. Пристрій автентифікується ключем доступу в заголовку X-Api-Key.
/// </summary>
[ApiController]
[Route("api/telemetry")]
[Produces("application/json")]
[Authorize(AuthenticationSchemes = ApiKeyDefaults.Scheme)]
public class TelemetryController(ITelemetryService telemetryService) : ControllerBase
{
    /// <summary>
    /// Приймає пакет відліків. Відліки з невідомим кодом вузла або часом «з майбутнього»
    /// відхиляються поодинці, решта зберігається.
    /// </summary>
    /// <response code="202">Пакет оброблено; у відповіді — кількість прийнятих і відхилених відліків.</response>
    /// <response code="400">Порушено структуру пакета.</response>
    /// <response code="401">Відсутній або недійсний ключ доступу.</response>
    [HttpPost]
    [ProducesResponseType<TelemetryResultDto>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TelemetryResultDto>> PostBatch(
        TelemetryBatchRequest request, CancellationToken cancellationToken)
    {
        var result = await telemetryService.SaveBatchAsync(User.GetDeviceId(), request, cancellationToken);
        return Accepted(result);
    }

    /// <summary>
    /// Сигнал присутності: пристрій на зв'язку, навіть якщо нових вимірювань немає.
    /// </summary>
    /// <response code="204">Сигнал зареєстровано.</response>
    /// <response code="401">Відсутній або недійсний ключ доступу.</response>
    [HttpPost("heartbeat")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Heartbeat(CancellationToken cancellationToken)
    {
        await telemetryService.RegisterHeartbeatAsync(User.GetDeviceId(), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Налаштування для пристрою: інтервал телеметрії та порогові правила для його вузлів.
    /// Пристрій періодично завантажує їх, щоб локальна оцінка режиму збігалася із серверною.
    /// </summary>
    /// <response code="200">Налаштування пристрою.</response>
    /// <response code="401">Відсутній або недійсний ключ доступу.</response>
    [HttpGet("config")]
    [ProducesResponseType<DeviceConfigurationDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DeviceConfigurationDto>> GetConfiguration(CancellationToken cancellationToken)
    {
        return await telemetryService.GetConfigurationAsync(User.GetDeviceId(), cancellationToken);
    }
}
