using HealthGear.Application.Metrics;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Довідник вимірюваних величин.
/// </summary>
[ApiController]
[Route("api/metrics")]
[Produces("application/json")]
public class MetricsController(IMetricService metricService) : ControllerBase
{
    /// <summary>
    /// Повертає всі метрики, впорядковані за кодом.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MetricDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MetricDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await metricService.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Повертає метрику за ідентифікатором.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<MetricDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MetricDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await metricService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Додає метрику до довідника.
    /// </summary>
    /// <response code="201">Метрику створено.</response>
    /// <response code="400">Некоректні дані запиту.</response>
    /// <response code="409">Метрика з таким кодом уже існує.</response>
    [HttpPost]
    [Authorize(Roles = AppRoles.Manager)]
    [ProducesResponseType<MetricDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MetricDto>> Create(CreateMetricRequest request, CancellationToken cancellationToken)
    {
        var metric = await metricService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = metric.Id }, metric);
    }
}
