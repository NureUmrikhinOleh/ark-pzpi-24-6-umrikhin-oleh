namespace HealthGear.Application.Telemetry;

/// <summary>
/// Налаштування, які IoT-пристрій завантажує із сервера.
/// </summary>
/// <param name="TelemetryIntervalSec">Очікуваний інтервал передавання телеметрії, с.</param>
/// <param name="Thresholds">Діючі порогові правила для вузлів пристрою; вузли без правила не наводяться.</param>
public record DeviceConfigurationDto(
    int TelemetryIntervalSec,
    IReadOnlyList<NodeThresholdDto> Thresholds);
