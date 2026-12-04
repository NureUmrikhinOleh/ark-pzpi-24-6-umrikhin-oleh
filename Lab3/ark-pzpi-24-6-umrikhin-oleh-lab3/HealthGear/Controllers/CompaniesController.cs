using HealthGear.Application.Companies;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Manager)]
public class CompaniesController(ICompanyService companyService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CompanyDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CompanyDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await companyService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await companyService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CompanyDto>> Create(SaveCompanyRequest request, CancellationToken cancellationToken)
    {
        var company = await companyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDto>> Update(
        int id, SaveCompanyRequest request, CancellationToken cancellationToken)
    {
        return Ok(await companyService.UpdateAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Видаляє компанію, якщо до неї не прив'язано пристроїв і користувачів.
    /// </summary>
    /// <response code="204">Компанію видалено.</response>
    /// <response code="404">Компанію не знайдено.</response>
    /// <response code="409">Компанія має пристрої або користувачів.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await companyService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
