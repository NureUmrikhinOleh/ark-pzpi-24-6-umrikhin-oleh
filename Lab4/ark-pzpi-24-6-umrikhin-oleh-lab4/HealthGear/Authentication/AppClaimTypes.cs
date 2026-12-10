namespace HealthGear.Authentication;

/// <summary>
/// Типи claim у токені JWT користувача.
/// </summary>
public static class AppClaimTypes
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";
    public const string CompanyId = "company_id";
    public const string Language = "lang";
    public const string UnitSystem = "units";
    public const string TimeZone = "tz";
}
