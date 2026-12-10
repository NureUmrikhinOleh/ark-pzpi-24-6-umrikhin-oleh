using HealthGear.Domain.Enums;

namespace HealthGear.Application.Analytics;

/// <summary>
/// Статистика роботи пристрою за період у системі одиниць і часовому поясі користувача.
/// </summary>
/// <param name="DeviceId">Ідентифікатор пристрою.</param>
/// <param name="SerialNumber">Серійний номер пристрою.</param>
/// <param name="FromUtc">Початок періоду (UTC).</param>
/// <param name="ToUtc">Кінець періоду (UTC).</param>
/// <param name="FromLocal">Початок періоду в часовому поясі користувача.</param>
/// <param name="ToLocal">Кінець періоду в часовому поясі користувача.</param>
/// <param name="TimeZone">Часовий пояс користувача.</param>
/// <param name="UnitSystem">Система одиниць, у якій наведено значення.</param>
/// <param name="Nodes">Статистика кожного вузла вимірювання.</param>
/// <param name="ModeShares">Частки періоду в робочих режимах.</param>
/// <param name="AnomalyCount">Кількість аномалій, що почалися за період.</param>
/// <param name="ConnectionLossCount">Кількість втрат зв'язку за період.</param>
public record DeviceStatisticsDto(
    int DeviceId,
    string SerialNumber,
    DateTime FromUtc,
    DateTime ToUtc,
    DateTimeOffset FromLocal,
    DateTimeOffset ToLocal,
    string TimeZone,
    UnitSystem UnitSystem,
    IReadOnlyList<NodeStatisticsDto> Nodes,
    IReadOnlyList<ModeShareDto> ModeShares,
    int AnomalyCount,
    int ConnectionLossCount);
