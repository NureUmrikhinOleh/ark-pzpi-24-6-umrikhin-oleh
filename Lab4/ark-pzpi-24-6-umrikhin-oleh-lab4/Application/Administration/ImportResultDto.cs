namespace HealthGear.Application.Administration;

/// <param name="Created">Кількість створених записів.</param>
/// <param name="Updated">Кількість оновлених записів.</param>
/// <param name="Errors">Записи, які не вдалося імпортувати, з причиною.</param>
public record ImportResultDto(int Created, int Updated, IReadOnlyList<string> Errors);
