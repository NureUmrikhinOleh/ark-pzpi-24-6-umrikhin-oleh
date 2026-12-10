namespace HealthGear.Application.Users;

public record SetUserBlockedRequest
{
    /// <example>true</example>
    public bool IsBlocked { get; init; }
}
