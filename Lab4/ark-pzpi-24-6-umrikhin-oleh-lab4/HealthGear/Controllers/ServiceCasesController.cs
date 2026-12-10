using HealthGear.Application.Analytics;
using HealthGear.Application.Common.Models;
using HealthGear.Application.ServiceCases;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Черга ремонтів (сервісні випадки).
/// </summary>
[ApiController]
[Route("api/service-cases")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Staff)]
public class ServiceCasesController(IServiceCaseService serviceCaseService, IAnalyticsService analyticsService)
    : ControllerBase
{
    /// <summary>
    /// Повертає чергу ремонтів: спершу вищий пріоритет, далі — давніші випадки.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<ServiceCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ServiceCaseDto>>> GetAll(
        [FromQuery] ServiceCaseQuery query, CancellationToken cancellationToken)
    {
        return Ok(await serviceCaseService.GetAllAsync(query, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ServiceCaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceCaseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await serviceCaseService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Створює сервісний випадок вручну (автоматичне створення виконує сервер після критичної події).
    /// </summary>
    /// <response code="201">Випадок створено.</response>
    /// <response code="400">Некоректні дані або неіснуючий пристрій.</response>
    /// <response code="409">Пристрій деактивовано.</response>
    [HttpPost]
    [ProducesResponseType<ServiceCaseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceCaseDto>> Create(
        CreateServiceCaseRequest request, CancellationToken cancellationToken)
    {
        var serviceCase = await serviceCaseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = serviceCase.Id }, serviceCase);
    }

    /// <response code="200">Випадок оновлено.</response>
    /// <response code="404">Випадок не знайдено.</response>
    /// <response code="409">Випадок закрито.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ServiceCaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceCaseDto>> Update(
        int id, UpdateServiceCaseRequest request, CancellationToken cancellationToken)
    {
        return Ok(await serviceCaseService.UpdateAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Змінює стан випадку: Open → InProgress → Resolved → Closed;
    /// також Open → Closed (хибна тривога) і Resolved → InProgress (повторне відкриття).
    /// </summary>
    /// <response code="200">Стан змінено.</response>
    /// <response code="400">Для переходу в Resolved не вказано висновок.</response>
    /// <response code="404">Випадок не знайдено.</response>
    /// <response code="409">Перехід між цими станами заборонено.</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<ServiceCaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceCaseDto>> ChangeStatus(
        int id, ChangeServiceCaseStatusRequest request, CancellationToken cancellationToken)
    {
        return Ok(await serviceCaseService.ChangeStatusAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Призначає випадок сервісному інженеру або знімає призначення.
    /// </summary>
    /// <response code="200">Призначення змінено.</response>
    /// <response code="400">Користувач не існує або не є активним інженером.</response>
    /// <response code="404">Випадок не знайдено.</response>
    /// <response code="409">Випадок закрито.</response>
    [HttpPatch("{id:int}/assign")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<ServiceCaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceCaseDto>> AssignEngineer(
        int id, AssignEngineerRequest request, CancellationToken cancellationToken)
    {
        return Ok(await serviceCaseService.AssignEngineerAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Порівнює показники пристрою до відкриття випадку та після ремонту:
    /// описова статистика, зміна середнього, t-критерій Велча й висновок про покращення.
    /// </summary>
    /// <param name="id">Ідентифікатор сервісного випадку.</param>
    /// <param name="windowHours">Тривалість кожного з періодів порівняння в годинах.</param>
    /// <param name="cancellationToken">Токен скасування.</param>
    /// <response code="200">Порівняння сформовано.</response>
    /// <response code="404">Випадок не знайдено.</response>
    /// <response code="409">Випадок ще не вирішено.</response>
    [HttpGet("{id:int}/repair-comparison")]
    [ProducesResponseType<RepairComparisonDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RepairComparisonDto>> CompareRepair(
        int id, [FromQuery] int windowHours = 24, CancellationToken cancellationToken = default)
    {
        return Ok(await analyticsService.CompareRepairAsync(id, windowHours, cancellationToken));
    }
}
