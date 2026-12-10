namespace HealthGear.Application.Auth;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
