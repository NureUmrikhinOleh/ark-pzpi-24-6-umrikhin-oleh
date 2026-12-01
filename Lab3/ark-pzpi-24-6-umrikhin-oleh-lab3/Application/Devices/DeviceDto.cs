using System.Linq.Expressions;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Devices;

public record DeviceDto(
    int Id,
    string SerialNumber,
    string Name,
    string? Location,
    int CompanyId,
    string CompanyName,
    int DeviceTypeId,
    string DeviceTypeName,
    ConnectionStatus ConnectionStatus,
    DateTime? LastSeenAt,
    int TelemetryIntervalSec,
    bool IsActive)
{
    public static Expression<Func<Device, DeviceDto>> Projection => device => new DeviceDto(
        device.Id,
        device.SerialNumber,
        device.Name,
        device.Location,
        device.CompanyId,
        device.Company.Name,
        device.DeviceTypeId,
        device.DeviceType.Name,
        device.ConnectionStatus,
        device.LastSeenAt,
        device.TelemetryIntervalSec,
        device.IsActive);
}
