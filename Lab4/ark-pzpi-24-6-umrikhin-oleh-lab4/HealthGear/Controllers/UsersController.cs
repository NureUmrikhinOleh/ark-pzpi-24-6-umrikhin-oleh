using HealthGear.Application.Users;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthGear.Controllers;

/// <summary>
/// Керування обліковими записами користувачів (лише керівник сервісного центру).
/// </summary>
[ApiController]
[Route("api/users")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Manager)]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(
        [FromQuery] UserFilter filter, CancellationToken cancellationToken)
    {
        return Ok(await userService.GetAllAsync(filter, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await userService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Створює обліковий запис персоналу або представника клієнта.
    /// </summary>
    /// <response code="201">Користувача створено.</response>
    /// <response code="400">Некоректні дані, роль не відповідає компанії, невідомий часовий пояс чи мова.</response>
    /// <response code="409">Адресу вже зареєстровано.</response>
    [HttpPost]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await userService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    /// <summary>
    /// Змінює ім'я, роль і компанію користувача.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Update(
        int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        return Ok(await userService.UpdateAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Блокує або розблоковує користувача; заблокований користувач не може увійти.
    /// </summary>
    [HttpPatch("{id:int}/block")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> SetBlocked(
        int id, SetUserBlockedRequest request, CancellationToken cancellationToken)
    {
        return Ok(await userService.SetBlockedAsync(id, request, cancellationToken));
    }

    /// <summary>
    /// Видаляє персональні дані користувача (GDPR): обліковий запис знеособлюється й блокується,
    /// а історія ремонтів зберігається.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Anonymize(int id, CancellationToken cancellationToken)
    {
        await userService.AnonymizeAsync(id, cancellationToken);
        return NoContent();
    }
}
