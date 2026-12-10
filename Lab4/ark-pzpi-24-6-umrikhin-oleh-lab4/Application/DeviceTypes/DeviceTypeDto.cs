using HealthGear.Domain.Entities;

namespace HealthGear.Application.DeviceTypes;

public record DeviceTypeDto(int Id, string Name, string? Description)
{
    public static DeviceTypeDto FromEntity(DeviceType deviceType)
    {
        return new DeviceTypeDto(deviceType.Id, deviceType.Name, deviceType.Description);
    }
}
