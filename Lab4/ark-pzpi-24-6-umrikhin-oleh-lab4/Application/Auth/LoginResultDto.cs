using HealthGear.Application.Users;

namespace HealthGear.Application.Auth;

/// <param name="AccessToken">Токен JWT, який передається в заголовку <c>Authorization: Bearer</c>.</param>
/// <param name="ExpiresAt">Момент закінчення дії токена (UTC).</param>
/// <param name="User">Профіль користувача, який увійшов.</param>
public record LoginResultDto(string AccessToken, DateTime ExpiresAt, UserDto User);
