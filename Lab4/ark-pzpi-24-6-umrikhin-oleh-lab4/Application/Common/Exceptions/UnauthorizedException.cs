namespace HealthGear.Application.Common.Exceptions;

/// <summary>
/// Облікові дані не підтверджено (невірний пароль, заблокований користувач).
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
