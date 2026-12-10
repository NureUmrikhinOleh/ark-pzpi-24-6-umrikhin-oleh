namespace HealthGear.Application.Common.Interfaces;

/// <summary>
/// Зовнішня мовна модель не відповіла або відповіла некоректно.
/// </summary>
public class LanguageModelUnavailableException : Exception
{
    public LanguageModelUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
