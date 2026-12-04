using HealthGear.Application.DeviceTypes;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Довідник типів (моделей) пристроїв.
/// </summary>
[ApiController]
[Route("api/device-types")]
[Produces("application/json")]
public class DeviceTypesController(IDeviceTypeService deviceTypeService) : ControllerBase
{
    /// <summary>
    /// Повертає всі типи пристроїв, впорядковані за назвою.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DeviceTypeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DeviceTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await deviceTypeService.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Повертає тип пристрою за ідентифікатором.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<DeviceTypeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceTypeDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await deviceTypeService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Додає тип пристрою до довідника.
    /// </summary>
    /// <response code="201">Тип пристрою створено.</response>
    /// <response code="400">Некоректні дані запиту.</response>
    /// <response code="409">Тип із такою назвою вже існує.</response>
    [HttpPost]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<DeviceTypeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DeviceTypeDto>> Create(
        CreateDeviceTypeRequest request, CancellationToken cancellationToken)
    {
        var deviceType = await deviceTypeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = deviceType.Id }, deviceType);
    }
}
