using System.Linq.Expressions;
using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Models;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.ServiceCases;

public class ServiceCaseService(IAppDbContext context, TimeProvider timeProvider) : IServiceCaseService
{
    /// <summary>
    /// Ранг пріоритету для сортування черги: менше значення — вище в черзі.
    /// </summary>
    private static readonly Expression<Func<ServiceCase, int>> PriorityRank = serviceCase =>
        serviceCase.Priority == ServiceCasePriority.Critical ? 0
        : serviceCase.Priority == ServiceCasePriority.High ? 1
        : serviceCase.Priority == ServiceCasePriority.Medium ? 2
        : 3;

    public async Task<PagedResult<ServiceCaseDto>> GetAllAsync(
        ServiceCaseQuery query, CancellationToken cancellationToken)
    {
        var serviceCases = context.ServiceCases.AsNoTracking();

        if (query.Status is not null)
        {
            serviceCases = serviceCases.Where(c => c.Status == query.Status);
        }

        if (query.Priority is not null)
        {
            serviceCases = serviceCases.Where(c => c.Priority == query.Priority);
        }

        if (query.DeviceId is not null)
        {
            serviceCases = serviceCases.Where(c => c.DeviceId == query.DeviceId);
        }

        if (query.AssignedEngineerId is not null)
        {
            serviceCases = serviceCases.Where(c => c.AssignedEngineerId == query.AssignedEngineerId);
        }

        var totalCount = await serviceCases.CountAsync(cancellationToken);
        var items = await serviceCases
            .OrderBy(PriorityRank)
            .ThenBy(c => c.OpenedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(ServiceCaseDto.Projection)
            .ToListAsync(cancellationToken);

        return new PagedResult<ServiceCaseDto>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<ServiceCaseDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await context.ServiceCases
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(ServiceCaseDto.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For<ServiceCase>(id);
    }

    public async Task<ServiceCaseDto> CreateAsync(CreateServiceCaseRequest request, CancellationToken cancellationToken)
    {
        var device = await context.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == request.DeviceId, cancellationToken)
            ?? throw new ValidationException($"Device with id '{request.DeviceId}' does not exist.");

        if (!device.IsActive)
        {
            throw new ConflictException($"Device '{device.SerialNumber}' is deactivated.");
        }

        var serviceCase = new ServiceCase
        {
            DeviceId = request.DeviceId,
            Title = request.Title.Trim(),
            Priority = request.Priority,
            Status = ServiceCaseStatus.Open,
            Source = ServiceCaseSource.Manual,
            OpenedAt = GetUtcNow()
        };

        context.ServiceCases.Add(serviceCase);
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(serviceCase.Id, cancellationToken);
    }

    public async Task<ServiceCaseDto> UpdateAsync(
        int id, UpdateServiceCaseRequest request, CancellationToken cancellationToken)
    {
        var serviceCase = await FindOpenForChangesAsync(id, cancellationToken);

        serviceCase.Title = request.Title.Trim();
        serviceCase.Priority = request.Priority;
        serviceCase.Verdict = NormalizeOptional(request.Verdict);

        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<ServiceCaseDto> ChangeStatusAsync(
        int id, ChangeServiceCaseStatusRequest request, CancellationToken cancellationToken)
    {
        var serviceCase = await FindAsync(id, cancellationToken);

        if (!ServiceCaseWorkflow.CanTransition(serviceCase.Status, request.Status))
        {
            throw new ConflictException(
                $"Service case status cannot be changed from {serviceCase.Status} to {request.Status}.");
        }

        var verdict = NormalizeOptional(request.Verdict) ?? serviceCase.Verdict;
        if (request.Status == ServiceCaseStatus.Resolved && verdict is null)
        {
            throw new ValidationException("A verdict is required to resolve a service case.");
        }

        serviceCase.Status = request.Status;
        serviceCase.Verdict = verdict;
        StampStatusTime(serviceCase, GetUtcNow());

        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<ServiceCaseDto> AssignEngineerAsync(
        int id, AssignEngineerRequest request, CancellationToken cancellationToken)
    {
        var serviceCase = await FindOpenForChangesAsync(id, cancellationToken);

        if (request.EngineerId is not null)
        {
            await EnsureAssignableEngineerAsync(request.EngineerId.Value, cancellationToken);
        }

        serviceCase.AssignedEngineerId = request.EngineerId;
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task<ServiceCase> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.ServiceCases.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw NotFoundException.For<ServiceCase>(id);
    }

    /// <summary>
    /// Повертає випадок, який ще можна змінювати: закритий випадок є частиною історії ремонтів.
    /// </summary>
    private async Task<ServiceCase> FindOpenForChangesAsync(int id, CancellationToken cancellationToken)
    {
        var serviceCase = await FindAsync(id, cancellationToken);

        if (serviceCase.Status == ServiceCaseStatus.Closed)
        {
            throw new ConflictException($"Service case {id} is closed and cannot be changed.");
        }

        return serviceCase;
    }

    private async Task EnsureAssignableEngineerAsync(int engineerId, CancellationToken cancellationToken)
    {
        var engineer = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == engineerId, cancellationToken)
            ?? throw new ValidationException($"User with id '{engineerId}' does not exist.");

        if (engineer.Role != UserRole.Engineer || engineer.IsBlocked)
        {
            throw new ValidationException($"User '{engineer.FullName}' is not an active service engineer.");
        }
    }

    private static void StampStatusTime(ServiceCase serviceCase, DateTime nowUtc)
    {
        switch (serviceCase.Status)
        {
            case ServiceCaseStatus.Resolved:
                serviceCase.ResolvedAt = nowUtc;
                break;
            case ServiceCaseStatus.Closed:
                serviceCase.ClosedAt = nowUtc;
                break;
            case ServiceCaseStatus.InProgress:
                // Повторне відкриття після невдалого ремонту скасовує попередню позначку вирішення.
                serviceCase.ResolvedAt = null;
                break;
        }
    }

    private DateTime GetUtcNow()
    {
        return timeProvider.GetUtcNow().UtcDateTime;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
