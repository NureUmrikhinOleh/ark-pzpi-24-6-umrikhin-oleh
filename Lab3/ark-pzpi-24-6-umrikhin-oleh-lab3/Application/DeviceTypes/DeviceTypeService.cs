using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.DeviceTypes;

public class DeviceTypeService(IAppDbContext context) : IDeviceTypeService
{
    public async Task<IReadOnlyList<DeviceTypeDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var deviceTypes = await context.DeviceTypes
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        return deviceTypes.Select(DeviceTypeDto.FromEntity).ToList();
    }

    public async Task<DeviceTypeDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var deviceType = await context.DeviceTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw NotFoundException.For<DeviceType>(id);

        return DeviceTypeDto.FromEntity(deviceType);
    }

    public async Task<DeviceTypeDto> CreateAsync(CreateDeviceTypeRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await context.DeviceTypes.AnyAsync(t => t.Name == name, cancellationToken))
        {
            throw new ConflictException($"Device type '{name}' already exists.");
        }

        var deviceType = new DeviceType
        {
            Name = name,
            Description = request.Description?.Trim()
        };

        context.DeviceTypes.Add(deviceType);
        await context.SaveChangesAsync(cancellationToken);

        return DeviceTypeDto.FromEntity(deviceType);
    }
}
