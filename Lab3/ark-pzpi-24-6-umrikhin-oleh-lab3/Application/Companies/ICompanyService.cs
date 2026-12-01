namespace HealthGear.Application.Companies;

/// <summary>
/// Операції з корпоративними клієнтами.
/// </summary>
public interface ICompanyService
{
    Task<IReadOnlyList<CompanyDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.NotFoundException">Компанію не знайдено.</exception>
    Task<CompanyDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<CompanyDto> CreateAsync(SaveCompanyRequest request, CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.NotFoundException">Компанію не знайдено.</exception>
    Task<CompanyDto> UpdateAsync(int id, SaveCompanyRequest request, CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.NotFoundException">Компанію не знайдено.</exception>
    /// <exception cref="Common.Exceptions.ConflictException">До компанії прив'язані пристрої або користувачі.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
