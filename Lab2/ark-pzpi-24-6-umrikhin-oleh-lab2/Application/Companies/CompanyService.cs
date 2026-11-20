using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Companies;

public class CompanyService(IAppDbContext context) : ICompanyService
{
    public async Task<IReadOnlyList<CompanyDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var companies = await context.Companies
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return companies.Select(CompanyDto.FromEntity).ToList();
    }

    public async Task<CompanyDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var company = await context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw NotFoundException.For<Company>(id);

        return CompanyDto.FromEntity(company);
    }

    public async Task<CompanyDto> CreateAsync(SaveCompanyRequest request, CancellationToken cancellationToken)
    {
        var company = new Company();
        ApplyRequest(company, request);

        context.Companies.Add(company);
        await context.SaveChangesAsync(cancellationToken);

        return CompanyDto.FromEntity(company);
    }

    public async Task<CompanyDto> UpdateAsync(int id, SaveCompanyRequest request, CancellationToken cancellationToken)
    {
        var company = await FindAsync(id, cancellationToken);
        ApplyRequest(company, request);

        await context.SaveChangesAsync(cancellationToken);

        return CompanyDto.FromEntity(company);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var company = await FindAsync(id, cancellationToken);

        // Пристрої та користувачі компанії містять історію вимірювань і ремонтів,
        // тому видалення дозволене лише для компанії без пов'язаних даних.
        var hasDependents = await context.Devices.AnyAsync(d => d.CompanyId == id, cancellationToken)
            || await context.Users.AnyAsync(u => u.CompanyId == id, cancellationToken);

        if (hasDependents)
        {
            throw new ConflictException($"Company '{company.Name}' has devices or users and cannot be deleted.");
        }

        context.Companies.Remove(company);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Company> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Companies.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw NotFoundException.For<Company>(id);
    }

    private static void ApplyRequest(Company company, SaveCompanyRequest request)
    {
        company.Name = request.Name.Trim();
        company.ContactEmail = request.ContactEmail.Trim();
        company.ContactPhone = string.IsNullOrWhiteSpace(request.ContactPhone)
            ? null
            : request.ContactPhone.Trim();
    }
}
