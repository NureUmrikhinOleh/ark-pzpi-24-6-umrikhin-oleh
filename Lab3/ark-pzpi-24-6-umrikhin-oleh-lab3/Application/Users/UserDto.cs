using System.Linq.Expressions;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Users;

public record UserDto(
    int Id,
    string Email,
    string FullName,
    UserType Type,
    UserRole Role,
    int? CompanyId,
    string? CompanyName,
    string TimeZone,
    string Language,
    UnitSystem UnitSystem,
    bool IsBlocked)
{
    public static Expression<Func<User, UserDto>> Projection => user => new UserDto(
        user.Id,
        user.Email,
        user.FullName,
        user.Type,
        user.Role,
        user.CompanyId,
        user.Company == null ? null : user.Company.Name,
        user.TimeZone,
        user.Language,
        user.UnitSystem,
        user.IsBlocked);
}
