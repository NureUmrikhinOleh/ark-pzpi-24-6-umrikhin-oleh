namespace HealthGear.Application.DeviceTypes;

/// <summary>
/// Операції з довідником типів пристроїв.
/// </summary>
public interface IDeviceTypeService
{
    Task<IReadOnlyList<DeviceTypeDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.NotFoundException">Тип пристрою не знайдено.</exception>
    Task<DeviceTypeDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.ConflictException">Тип із такою назвою вже існує.</exception>
    Task<DeviceTypeDto> CreateAsync(CreateDeviceTypeRequest request, CancellationToken cancellationToken);
}
