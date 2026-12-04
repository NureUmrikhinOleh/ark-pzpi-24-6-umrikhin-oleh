using HealthGear.Domain.Enums;

namespace HealthGear.Application.Analytics;

/// <summary>
/// Порівняння робочих режимів пристрою до і після ремонту.
/// </summary>
/// <param name="ServiceCaseId">Ідентифікатор сервісного випадку.</param>
/// <param name="DeviceId">Ідентифікатор пристрою.</param>
/// <param name="BeforeFromUtc">Початок періоду «до» (UTC).</param>
/// <param name="BeforeToUtc">Кінець періоду «до»: момент відкриття випадку.</param>
/// <param name="AfterFromUtc">Початок періоду «після»: момент вирішення випадку.</param>
/// <param name="AfterToUtc">Кінець періоду «після» (UTC).</param>
/// <param name="UnitSystem">Система одиниць, у якій наведено значення.</param>
/// <param name="Metrics">Порівняння за кожним вузлом вимірювання.</param>
public record RepairComparisonDto(
    int ServiceCaseId,
    int DeviceId,
    DateTime BeforeFromUtc,
    DateTime BeforeToUtc,
    DateTime AfterFromUtc,
    DateTime AfterToUtc,
    UnitSystem UnitSystem,
    IReadOnlyList<MetricComparisonDto> Metrics);
