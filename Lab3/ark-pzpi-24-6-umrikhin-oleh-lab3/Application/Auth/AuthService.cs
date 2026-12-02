using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Security;
using HealthGear.Application.Users;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Auth;

public class AuthService(IAppDbContext context, IAccessTokenIssuer tokenIssuer) : IAuthService
{
    // Однакове повідомлення для невідомої адреси й невірного пароля
    // не дає з'ясувати, які адреси зареєстровано в системі.
    private const string InvalidCredentialsMessage = "Invalid email or password.";

    public async Task<LoginResultDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = UserService.NormalizeEmail(request.Email);
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        if (user.IsBlocked)
        {
            throw new UnauthorizedException("The user account is blocked.");
        }

        var token = tokenIssuer.Issue(user);
        var profile = await context.Users
            .AsNoTracking()
            .Where(u => u.Id == user.Id)
            .Select(UserDto.Projection)
            .SingleAsync(cancellationToken);

        return new LoginResultDto(token.Token, token.ExpiresAt, profile);
    }
}
