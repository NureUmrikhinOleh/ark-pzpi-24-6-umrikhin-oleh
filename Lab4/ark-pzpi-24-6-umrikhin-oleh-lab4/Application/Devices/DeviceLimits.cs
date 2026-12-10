namespace HealthGear.Application.Devices;

/// <summary>
/// Допустимі межі параметрів пристрою.
/// </summary>
public static class DeviceLimits
{
    public const int MinTelemetryIntervalSec = 5;

    /// <summary>Довший інтервал не дає вчасно помітити втрату зв'язку.</summary>
    public const int MaxTelemetryIntervalSec = 3600;
}
