namespace HealthGear.Application.Common.Interfaces;

/// <param name="Token">Підписаний токен JWT.</param>
/// <param name="ExpiresAt">Момент закінчення дії токена (UTC).</param>
public record AccessToken(string Token, DateTime ExpiresAt);
