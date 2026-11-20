using HealthGear.Application.Common.Models;

namespace HealthGear.Application.ServiceCases;

/// <summary>
/// Черга ремонтів.
/// </summary>
public interface IServiceCaseService
{
    Task<PagedResult<ServiceCaseDto>> GetAllAsync(ServiceCaseQuery query, CancellationToken cancellationToken);

    Task<ServiceCaseDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ServiceCaseDto> CreateAsync(CreateServiceCaseRequest request, CancellationToken cancellationToken);

    Task<ServiceCaseDto> UpdateAsync(int id, UpdateServiceCaseRequest request, CancellationToken cancellationToken);

    Task<ServiceCaseDto> ChangeStatusAsync(
        int id, ChangeServiceCaseStatusRequest request, CancellationToken cancellationToken);

    Task<ServiceCaseDto> AssignEngineerAsync(
        int id, AssignEngineerRequest request, CancellationToken cancellationToken);
}
