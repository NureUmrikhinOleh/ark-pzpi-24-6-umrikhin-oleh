namespace HealthGear.Application.Devices;

/// <summary>
/// Стан пристрою разом із його вузлами вимірювання.
/// </summary>
public record DeviceDetailsDto(DeviceDto Device, IReadOnlyList<MeasurementNodeDto> Nodes);
