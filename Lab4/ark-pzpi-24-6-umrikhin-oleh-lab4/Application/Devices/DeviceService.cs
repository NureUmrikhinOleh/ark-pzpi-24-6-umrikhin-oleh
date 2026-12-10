using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Security;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Devices;

public class DeviceService(IAppDbContext context, ICurrentUser currentUser) : IDeviceService
{
    public async Task<IReadOnlyList<DeviceDto>> GetAllAsync(DeviceFilter filter, CancellationToken cancellationToken)
    {
        var query = context.Devices.AsNoTracking().VisibleTo(currentUser);

        if (!filter.IncludeInactive)
        {
            query = query.Where(d => d.IsActive);
        }

        if (filter.CompanyId is not null)
        {
            query = query.Where(d => d.CompanyId == filter.CompanyId);
        }

        if (filter.Status is not null)
        {
            query = query.Where(d => d.ConnectionStatus == filter.Status);
        }

        return await query
            .OrderBy(d => d.SerialNumber)
            .Select(DeviceDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<DeviceDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var device = await GetDtoAsync(id, cancellationToken);
        return await WithNodesAsync(device, cancellationToken);
    }

    public async Task<DeviceDetailsDto> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken)
    {
        var normalizedSerial = serialNumber.Trim();

        var device = await context.Devices
            .AsNoTracking()
            .Where(d => d.SerialNumber == normalizedSerial)
            .Select(DeviceDto.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Device with serial number '{normalizedSerial}' was not found.");

        return await WithNodesAsync(device, cancellationToken);
    }

    public async Task<DeviceRegisteredDto> RegisterAsync(CreateDeviceRequest request, CancellationToken cancellationToken)
    {
        await EnsureReferencesExistAsync(request.CompanyId, request.DeviceTypeId, cancellationToken);

        var serialNumber = request.SerialNumber.Trim();
        if (await context.Devices.AnyAsync(d => d.SerialNumber == serialNumber, cancellationToken))
        {
            throw new ConflictException($"Device with serial number '{serialNumber}' is already registered.");
        }

        var apiKey = ApiKeyHasher.GenerateKey();
        var device = new Device
        {
            CompanyId = request.CompanyId,
            DeviceTypeId = request.DeviceTypeId,
            SerialNumber = serialNumber,
            Name = request.Name.Trim(),
            Location = NormalizeOptional(request.Location),
            TelemetryIntervalSec = request.TelemetryIntervalSec,
            ApiKeyHash = ApiKeyHasher.Hash(apiKey)
        };

        context.Devices.Add(device);
        await context.SaveChangesAsync(cancellationToken);

        return new DeviceRegisteredDto(await GetDtoAsync(device.Id, cancellationToken), apiKey);
    }

    public async Task<DeviceDto> UpdateAsync(int id, UpdateDeviceRequest request, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        await EnsureReferencesExistAsync(request.CompanyId, request.DeviceTypeId, cancellationToken);

        device.CompanyId = request.CompanyId;
        device.DeviceTypeId = request.DeviceTypeId;
        device.Name = request.Name.Trim();
        device.Location = NormalizeOptional(request.Location);
        device.TelemetryIntervalSec = request.TelemetryIntervalSec;

        await context.SaveChangesAsync(cancellationToken);

        return await GetDtoAsync(id, cancellationToken);
    }

    public async Task DeactivateAsync(int id, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);

        // Пристрій не видаляється фізично, щоб зберегти історію вимірювань і ремонтів.
        // Деактивований пристрій більше не проходить автентифікацію за ключем доступу.
        device.IsActive = false;

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<DeviceApiKeyDto> ReissueApiKeyAsync(int id, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);

        if (!device.IsActive)
        {
            throw new ConflictException($"Device '{device.SerialNumber}' is deactivated.");
        }

        var apiKey = ApiKeyHasher.GenerateKey();
        device.ApiKeyHash = ApiKeyHasher.Hash(apiKey);

        await context.SaveChangesAsync(cancellationToken);

        return new DeviceApiKeyDto(device.Id, apiKey);
    }

    public async Task<IReadOnlyList<MeasurementNodeDto>> GetNodesAsync(int deviceId, CancellationToken cancellationToken)
    {
        await EnsureDeviceExistsAsync(deviceId, cancellationToken);
        return await QueryNodesAsync(deviceId, cancellationToken);
    }

    public async Task<MeasurementNodeDto> AddNodeAsync(
        int deviceId, CreateMeasurementNodeRequest request, CancellationToken cancellationToken)
    {
        await EnsureDeviceExistsAsync(deviceId, cancellationToken);

        if (!await context.Metrics.AnyAsync(m => m.Id == request.MetricId, cancellationToken))
        {
            throw new ValidationException($"Metric with id '{request.MetricId}' does not exist.");
        }

        var code = request.Code.Trim().ToUpperInvariant();
        if (await context.MeasurementNodes.AnyAsync(n => n.DeviceId == deviceId && n.Code == code, cancellationToken))
        {
            throw new ConflictException($"Device already has a measurement node with code '{code}'.");
        }

        var node = new MeasurementNode
        {
            DeviceId = deviceId,
            MetricId = request.MetricId,
            Code = code
        };

        context.MeasurementNodes.Add(node);
        await context.SaveChangesAsync(cancellationToken);

        return await context.MeasurementNodes
            .AsNoTracking()
            .Where(n => n.Id == node.Id)
            .Select(MeasurementNodeDto.Projection)
            .SingleAsync(cancellationToken);
    }

    private async Task<Device> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Devices.FirstOrDefaultAsync(d => d.Id == id, cancellationToken)
            ?? throw NotFoundException.For<Device>(id);
    }

    private async Task<DeviceDto> GetDtoAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Devices
            .AsNoTracking()
            .VisibleTo(currentUser)
            .Where(d => d.Id == id)
            .Select(DeviceDto.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For<Device>(id);
    }

    private async Task<DeviceDetailsDto> WithNodesAsync(DeviceDto device, CancellationToken cancellationToken)
    {
        var nodes = await QueryNodesAsync(device.Id, cancellationToken);
        return new DeviceDetailsDto(device, nodes);
    }

    private async Task<IReadOnlyList<MeasurementNodeDto>> QueryNodesAsync(int deviceId, CancellationToken cancellationToken)
    {
        return await context.MeasurementNodes
            .AsNoTracking()
            .Where(n => n.DeviceId == deviceId)
            .OrderBy(n => n.Code)
            .Select(MeasurementNodeDto.Projection)
            .ToListAsync(cancellationToken);
    }

    private async Task EnsureDeviceExistsAsync(int deviceId, CancellationToken cancellationToken)
    {
        if (!await context.Devices.AnyAsync(d => d.Id == deviceId, cancellationToken))
        {
            throw NotFoundException.For<Device>(deviceId);
        }
    }

    private async Task EnsureReferencesExistAsync(int companyId, int deviceTypeId, CancellationToken cancellationToken)
    {
        if (!await context.Companies.AnyAsync(c => c.Id == companyId, cancellationToken))
        {
            throw new ValidationException($"Company with id '{companyId}' does not exist.");
        }

        if (!await context.DeviceTypes.AnyAsync(t => t.Id == deviceTypeId, cancellationToken))
        {
            throw new ValidationException($"Device type with id '{deviceTypeId}' does not exist.");
        }
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
