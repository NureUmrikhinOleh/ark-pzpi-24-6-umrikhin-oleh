using HealthGear.Application.ThresholdRules;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Порогові правила, за якими виявляються аномальні режими роботи.
/// </summary>
[ApiController]
[Route("api/threshold-rules")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Staff)]
public class ThresholdRulesController(IThresholdRuleService thresholdRuleService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ThresholdRuleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ThresholdRuleDto>>> GetAll(
        [FromQuery] ThresholdRuleFilter filter, CancellationToken cancellationToken)
    {
        return Ok(await thresholdRuleService.GetAllAsync(filter, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ThresholdRuleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ThresholdRuleDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await thresholdRuleService.GetByIdAsync(id, cancellationToken));
    }

    /// <response code="201">Правило створено.</response>
    /// <response code="400">Некоректні дані, однакові пороги або неіснуючий тип пристрою чи метрика.</response>
    /// <response code="409">Для цього типу пристрою й метрики правило вже існує.</response>
    [HttpPost]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<ThresholdRuleDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ThresholdRuleDto>> Create(
        SaveThresholdRuleRequest request, CancellationToken cancellationToken)
    {
        var rule = await thresholdRuleService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = rule.Id }, rule);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<ThresholdRuleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ThresholdRuleDto>> Update(
        int id, SaveThresholdRuleRequest request, CancellationToken cancellationToken)
    {
        return Ok(await thresholdRuleService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await thresholdRuleService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
