using System.Linq.Expressions;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

public record ServiceCaseDto(
    int Id,
    int DeviceId,
    string DeviceSerialNumber,
    string DeviceName,
    string Title,
    ServiceCaseStatus Status,
    ServiceCasePriority Priority,
    ServiceCaseSource Source,
    int? AssignedEngineerId,
    string? AssignedEngineerName,
    string? Verdict,
    DateTime OpenedAt,
    DateTime? ResolvedAt,
    DateTime? ClosedAt)
{
    public static Expression<Func<ServiceCase, ServiceCaseDto>> Projection => serviceCase => new ServiceCaseDto(
        serviceCase.Id,
        serviceCase.DeviceId,
        serviceCase.Device.SerialNumber,
        serviceCase.Device.Name,
        serviceCase.Title,
        serviceCase.Status,
        serviceCase.Priority,
        serviceCase.Source,
        serviceCase.AssignedEngineerId,
        serviceCase.AssignedEngineer == null ? null : serviceCase.AssignedEngineer.FullName,
        serviceCase.Verdict,
        serviceCase.OpenedAt,
        serviceCase.ResolvedAt,
        serviceCase.ClosedAt);
}
