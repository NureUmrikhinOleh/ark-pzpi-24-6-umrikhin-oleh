using HealthGear.Application.Diagnostics;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Підсумки діагностичного журналу сервісного випадку, сформовані мовною моделлю.
/// </summary>
[ApiController]
[Route("api/service-cases/{serviceCaseId:int}/summaries")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Staff)]
public class DiagnosticSummariesController(IDiagnosticSummaryService summaryService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DiagnosticSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<DiagnosticSummaryDto>>> GetAll(
        int serviceCaseId, CancellationToken cancellationToken)
    {
        return Ok(await summaryService.GetAllAsync(serviceCaseId, cancellationToken));
    }

    /// <summary>
    /// Формує підсумок журналу подій випадку мовою користувача. Кожне твердження містить
    /// посилання виду [E123] на подію журналу; відповідь моделі без жодного коректного посилання
    /// відхиляється, і тоді підсумок формує резервний алгоритм.
    /// </summary>
    /// <response code="201">Підсумок сформовано.</response>
    /// <response code="404">Випадок не знайдено.</response>
    /// <response code="409">Журнал випадку порожній.</response>
    [HttpPost]
    [ProducesResponseType<DiagnosticSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DiagnosticSummaryDto>> Create(
        int serviceCaseId, CreateDiagnosticSummaryRequest request, CancellationToken cancellationToken)
    {
        var summary = await summaryService.CreateAsync(serviceCaseId, request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { serviceCaseId }, summary);
    }
}
