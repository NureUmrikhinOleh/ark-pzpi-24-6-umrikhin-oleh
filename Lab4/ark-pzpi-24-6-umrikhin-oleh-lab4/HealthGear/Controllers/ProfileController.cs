using HealthGear.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Власний профіль автентифікованого користувача будь-якої ролі.
/// </summary>
[ApiController]
[Route("api/users/me")]
[Produces("application/json")]
[Authorize]
public class ProfileController(IUserService userService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserDto>> GetProfile(CancellationToken cancellationToken)
    {
        return Ok(await userService.GetProfileAsync(cancellationToken));
    }

    /// <summary>
    /// Змінює власні налаштування: ім'я, часовий пояс, мову та систему одиниць.
    /// Нові налаштування потрапляють у токен після повторного входу.
    /// </summary>
    [HttpPut]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> UpdateProfile(
        UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        return Ok(await userService.UpdateProfileAsync(request, cancellationToken));
    }

    [HttpPost("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await userService.ChangePasswordAsync(request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Вивантажує всі персональні дані поточного користувача (право на доступ до даних за GDPR).
    /// </summary>
    [HttpGet("personal-data")]
    [ProducesResponseType<PersonalDataExportDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PersonalDataExportDto>> ExportPersonalData(CancellationToken cancellationToken)
    {
        return Ok(await userService.ExportPersonalDataAsync(cancellationToken));
    }
}
