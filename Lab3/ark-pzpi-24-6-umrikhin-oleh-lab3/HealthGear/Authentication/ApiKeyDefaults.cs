namespace HealthGear.Authentication;

/// <summary>
/// Константи схеми автентифікації IoT-пристроїв за ключем доступу.
/// </summary>
public static class ApiKeyDefaults
{
    public const string Scheme = "ApiKey";

    public const string HeaderName = "X-Api-Key";

    /// <summary>Тип claim, у якому зберігається ідентифікатор автентифікованого пристрою.</summary>
    public const string DeviceIdClaimType = "device_id";
}
