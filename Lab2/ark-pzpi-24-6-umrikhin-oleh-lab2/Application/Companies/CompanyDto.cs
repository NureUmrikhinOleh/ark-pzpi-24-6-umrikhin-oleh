using HealthGear.Domain.Entities;

namespace HealthGear.Application.Companies;

public record CompanyDto(int Id, string Name, string ContactEmail, string? ContactPhone)
{
    public static CompanyDto FromEntity(Company company)
    {
        return new CompanyDto(company.Id, company.Name, company.ContactEmail, company.ContactPhone);
    }
}
