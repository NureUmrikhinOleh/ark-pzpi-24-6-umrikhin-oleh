namespace HealthGear.Application.Users;

/// <summary>
/// Керування обліковими записами користувачів і власним профілем.
/// </summary>
public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(UserFilter filter, CancellationToken cancellationToken);

    Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);

    Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken);

    Task<UserDto> SetBlockedAsync(int id, SetUserBlockedRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Знеособлює обліковий запис (право на видалення за GDPR), зберігаючи історію ремонтів.
    /// </summary>
    Task AnonymizeAsync(int id, CancellationToken cancellationToken);

    Task<UserDto> GetProfileAsync(CancellationToken cancellationToken);

    Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken);

    Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);

    Task<PersonalDataExportDto> ExportPersonalDataAsync(CancellationToken cancellationToken);
}
