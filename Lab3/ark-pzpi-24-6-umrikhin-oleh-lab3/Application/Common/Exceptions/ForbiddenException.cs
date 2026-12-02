namespace HealthGear.Application.Common.Exceptions;

/// <summary>
/// Користувача автентифіковано, але він не має права на цю дію.
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}
