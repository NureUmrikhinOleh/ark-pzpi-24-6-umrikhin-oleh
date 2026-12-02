using HealthGear.Domain.Entities;

namespace HealthGear.Application.Common.Interfaces;

/// <summary>
/// Видає токен доступу користувачу, який пройшов автентифікацію.
/// </summary>
public interface IAccessTokenIssuer
{
    AccessToken Issue(User user);
}
