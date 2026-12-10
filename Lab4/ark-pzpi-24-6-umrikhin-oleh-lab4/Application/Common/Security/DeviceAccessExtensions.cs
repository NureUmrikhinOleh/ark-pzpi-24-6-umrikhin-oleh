using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Common.Security;

/// <summary>
/// Обмеження видимості пристроїв: представник клієнта бачить лише пристрої своєї компанії.
/// </summary>
public static class DeviceAccessExtensions
{
    public static IQueryable<Device> VisibleTo(this IQueryable<Device> devices, ICurrentUser currentUser)
    {
        return currentUser.RestrictedCompanyId is { } companyId
            ? devices.Where(d => d.CompanyId == companyId)
            : devices;
    }

    /// <summary>
    /// Перевіряє, що пристрій існує і доступний користувачу.
    /// Чужий пристрій видається за неіснуючий, щоб не розкривати реєстр інших компаній.
    /// </summary>
    public static async Task EnsureVisibleAsync(
        this IQueryable<Device> devices, int deviceId, ICurrentUser currentUser, CancellationToken cancellationToken)
    {
        if (!await devices.VisibleTo(currentUser).AnyAsync(d => d.Id == deviceId, cancellationToken))
        {
            throw NotFoundException.For<Device>(deviceId);
        }
    }
}
