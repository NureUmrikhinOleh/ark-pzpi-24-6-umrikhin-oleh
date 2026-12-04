using HealthGear.Application.Devices;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

[ApiController]
[Route("api/devices")]
[Produces("application/json")]
public class DevicesController(IDeviceService deviceService) : ControllerBase
{
    /// <summary>
    /// Повертає список пристроїв з необов'язковими фільтрами за компанією та станом зв'язку.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DeviceDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetAll(
        [FromQuery] DeviceFilter filter, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.GetAllAsync(filter, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<DeviceDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Шукає пристрій за серійним номером (наприклад, зчитаним із QR-коду).
    /// </summary>
    [HttpGet("by-serial/{serialNumber}")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType<DeviceDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceDetailsDto>> GetBySerialNumber(
        string serialNumber, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.GetBySerialNumberAsync(serialNumber, cancellationToken));
    }

    /// <summary>
    /// Реєструє пристрій і видає ключ доступу. Ключ повертається лише в цій відповіді.
    /// </summary>
    /// <response code="201">Пристрій зареєстровано.</response>
    /// <response code="400">Некоректні дані або неіснуюча компанія чи тип пристрою.</response>
    /// <response code="409">Серійний номер уже зареєстровано.</response>
    [HttpPost]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<DeviceRegisteredDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DeviceRegisteredDto>> Register(
        CreateDeviceRequest request, CancellationToken cancellationToken)
    {
        var result = await deviceService.RegisterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Device.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<DeviceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceDto>> Update(
        int id, UpdateDeviceRequest request, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.UpdateAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Деактивує пристрій (логічне видалення): історія вимірювань і ремонтів зберігається.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        await deviceService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Перевипускає ключ доступу пристрою; попередній ключ одразу перестає діяти.
    /// </summary>
    /// <response code="200">Новий ключ видано.</response>
    /// <response code="404">Пристрій не знайдено.</response>
    /// <response code="409">Пристрій деактивовано.</response>
    [HttpPost("{id:int}/api-key")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<DeviceApiKeyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DeviceApiKeyDto>> ReissueApiKey(int id, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.ReissueApiKeyAsync(id, cancellationToken));
    }

    [HttpGet("{id:int}/nodes")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType<IReadOnlyList<MeasurementNodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<MeasurementNodeDto>>> GetNodes(
        int id, CancellationToken cancellationToken)
    {
        return Ok(await deviceService.GetNodesAsync(id, cancellationToken));
    }

    /// <summary>
    /// Додає до пристрою вузол вимірювання (датчик).
    /// </summary>
    /// <response code="201">Вузол додано.</response>
    /// <response code="400">Некоректні дані або неіснуюча метрика.</response>
    /// <response code="404">Пристрій не знайдено.</response>
    /// <response code="409">Вузол із таким кодом на пристрої вже є.</response>
    [HttpPost("{id:int}/nodes")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<MeasurementNodeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MeasurementNodeDto>> AddNode(
        int id, CreateMeasurementNodeRequest request, CancellationToken cancellationToken)
    {
        var node = await deviceService.AddNodeAsync(id, request, cancellationToken);
        return CreatedAtAction(nameof(GetNodes), new { id }, node);
    }
}
