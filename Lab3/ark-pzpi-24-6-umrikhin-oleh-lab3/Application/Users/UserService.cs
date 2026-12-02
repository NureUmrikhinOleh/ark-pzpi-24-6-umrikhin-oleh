using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Localization;
using HealthGear.Application.Common.Security;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Users;

public class UserService(IAppDbContext context, ICurrentUser currentUser, TimeProvider timeProvider) : IUserService
{
    public const int MinPasswordLength = 8;

    private const string AnonymizedName = "Deleted user";
    private const string AnonymizedEmailDomain = "anonymized.invalid";

    public static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(UserFilter filter, CancellationToken cancellationToken)
    {
        var users = context.Users.AsNoTracking();

        if (filter.Role is not null)
        {
            users = users.Where(u => u.Role == filter.Role);
        }

        if (filter.CompanyId is not null)
        {
            users = users.Where(u => u.CompanyId == filter.CompanyId);
        }

        if (!filter.IncludeBlocked)
        {
            users = users.Where(u => !u.IsBlocked);
        }

        return await users
            .OrderBy(u => u.FullName)
            .Select(UserDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(UserDto.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For<User>(id);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        if (await context.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new ConflictException($"User with email '{email}' already exists.");
        }

        await EnsureCompanyMatchesRoleAsync(request.Role, request.CompanyId, cancellationToken);
        EnsureValidPreferences(request.TimeZone, request.Language);

        var user = new User
        {
            Email = email,
            PasswordHash = PasswordHasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            Role = request.Role,
            Type = GetUserType(request.Role),
            CompanyId = request.CompanyId,
            TimeZone = request.TimeZone.Trim(),
            Language = request.Language.Trim().ToLowerInvariant(),
            UnitSystem = request.UnitSystem
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);
        await EnsureCompanyMatchesRoleAsync(request.Role, request.CompanyId, cancellationToken);

        if (id == currentUser.UserId && request.Role != UserRole.Manager)
        {
            // Інакше система може залишитися без жодного керівника.
            throw new ConflictException("You cannot remove the manager role from your own account.");
        }

        user.FullName = request.FullName.Trim();
        user.Role = request.Role;
        user.Type = GetUserType(request.Role);
        user.CompanyId = request.CompanyId;

        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<UserDto> SetBlockedAsync(int id, SetUserBlockedRequest request, CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);

        if (id == currentUser.UserId && request.IsBlocked)
        {
            throw new ConflictException("You cannot block your own account.");
        }

        user.IsBlocked = request.IsBlocked;
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task AnonymizeAsync(int id, CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);

        if (id == currentUser.UserId)
        {
            throw new ConflictException("You cannot delete your own account.");
        }

        // Обліковий запис не видаляється фізично: на нього посилаються закриті сервісні випадки.
        // Персональні дані замінюються, а вхід стає неможливим.
        user.Email = $"deleted-{user.Id}@{AnonymizedEmailDomain}";
        user.FullName = AnonymizedName;
        user.PasswordHash = PasswordHasher.Hash(ApiKeyHasher.GenerateKey());
        user.IsBlocked = true;

        var activeCases = await context.ServiceCases
            .Where(c => c.AssignedEngineerId == id
                        && c.Status != ServiceCaseStatus.Resolved
                        && c.Status != ServiceCaseStatus.Closed)
            .ToListAsync(cancellationToken);

        foreach (var serviceCase in activeCases)
        {
            serviceCase.AssignedEngineerId = null;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<UserDto> GetProfileAsync(CancellationToken cancellationToken)
    {
        return GetByIdAsync(currentUser.GetRequiredUserId(), cancellationToken);
    }

    public async Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        EnsureValidPreferences(request.TimeZone, request.Language);

        var user = await FindAsync(currentUser.GetRequiredUserId(), cancellationToken);
        user.FullName = request.FullName.Trim();
        user.TimeZone = request.TimeZone.Trim();
        user.Language = request.Language.Trim().ToLowerInvariant();
        user.UnitSystem = request.UnitSystem;

        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await FindAsync(currentUser.GetRequiredUserId(), cancellationToken);

        if (!PasswordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException("The current password is incorrect.");
        }

        user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PersonalDataExportDto> ExportPersonalDataAsync(CancellationToken cancellationToken)
    {
        var profile = await GetProfileAsync(cancellationToken);
        var caseIds = await context.ServiceCases
            .AsNoTracking()
            .Where(c => c.AssignedEngineerId == profile.Id)
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        return new PersonalDataExportDto(profile, caseIds, timeProvider.GetUtcNow().UtcDateTime);
    }

    private async Task<User> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw NotFoundException.For<User>(id);
    }

    /// <summary>
    /// Представник клієнта завжди належить компанії, а персонал сервісного центру — ні.
    /// </summary>
    private async Task EnsureCompanyMatchesRoleAsync(UserRole role, int? companyId, CancellationToken cancellationToken)
    {
        if (role == UserRole.Client && companyId is null)
        {
            throw new ValidationException("A company is required for a client user.");
        }

        if (role != UserRole.Client && companyId is not null)
        {
            throw new ValidationException("Service center staff cannot belong to a client company.");
        }

        if (companyId is not null && !await context.Companies.AnyAsync(c => c.Id == companyId, cancellationToken))
        {
            throw new ValidationException($"Company with id '{companyId}' does not exist.");
        }
    }

    private static void EnsureValidPreferences(string timeZone, string language)
    {
        if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZone.Trim(), out _))
        {
            throw new ValidationException($"Unknown time zone '{timeZone}'.");
        }

        if (!SupportedLanguages.IsSupported(language.Trim().ToLowerInvariant()))
        {
            throw new ValidationException(
                $"Language '{language}' is not supported. Use one of: {string.Join(", ", SupportedLanguages.All)}.");
        }
    }

    private static UserType GetUserType(UserRole role)
    {
        return role == UserRole.Client ? UserType.CompanyRepresentative : UserType.Staff;
    }
}
