namespace HealthGear.Application.Devices;

/// <summary>
/// Реєстр пристроїв та їхніх вузлів вимірювання.
/// </summary>
public interface IDeviceService
{
    Task<IReadOnlyList<DeviceDto>> GetAllAsync(DeviceFilter filter, CancellationToken cancellationToken);

    Task<DeviceDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<DeviceDetailsDto> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken);

    Task<DeviceRegisteredDto> RegisterAsync(CreateDeviceRequest request, CancellationToken cancellationToken);

    Task<DeviceDto> UpdateAsync(int id, UpdateDeviceRequest request, CancellationToken cancellationToken);

    Task DeactivateAsync(int id, CancellationToken cancellationToken);

    Task<DeviceApiKeyDto> ReissueApiKeyAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MeasurementNodeDto>> GetNodesAsync(int deviceId, CancellationToken cancellationToken);

    Task<MeasurementNodeDto> AddNodeAsync(
        int deviceId, CreateMeasurementNodeRequest request, CancellationToken cancellationToken);
}
