using System.Linq.Expressions;
using HealthGear.Application.Common.Localization;
using HealthGear.Application.Common.Time;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Measurements;

/// <param name="Id">Ідентифікатор відліку.</param>
/// <param name="NodeCode">Код вузла вимірювання.</param>
/// <param name="MetricCode">Код метрики.</param>
/// <param name="Unit">Одиниця виміру в системі одиниць користувача.</param>
/// <param name="Seq">Порядковий номер відліку на пристрої.</param>
/// <param name="MeasuredAt">Час вимірювання (UTC).</param>
/// <param name="MeasuredAtLocal">Час вимірювання в часовому поясі користувача.</param>
/// <param name="Value">Значення в системі одиниць користувача.</param>
/// <param name="IsValid">Чи вважається відлік коректним.</param>
public record MeasurementDto(
    long Id,
    string NodeCode,
    string MetricCode,
    string Unit,
    long Seq,
    DateTime MeasuredAt,
    DateTimeOffset MeasuredAtLocal,
    decimal Value,
    bool IsValid)
{
    private const int ValuePrecision = 4;

    /// <summary>
    /// Дані відліку, які вибираються з БД; переведення в одиниці й час користувача виконується після вибірки.
    /// </summary>
    public static Expression<Func<Measurement, StoredMeasurement>> Projection => measurement => new StoredMeasurement(
        measurement.Id,
        measurement.Node.Code,
        measurement.Node.Metric.Code,
        measurement.Node.Metric.Unit,
        measurement.Seq,
        measurement.MeasuredAt,
        measurement.Value,
        measurement.IsValid);

    public static MeasurementDto ForUser(StoredMeasurement stored, UnitSystem unitSystem, string timeZone)
    {
        var value = UnitConverter.ConvertValue((double)stored.Value, stored.Unit, unitSystem);

        return new MeasurementDto(
            stored.Id,
            stored.NodeCode,
            stored.MetricCode,
            UnitConverter.GetDisplayUnit(stored.Unit, unitSystem),
            stored.Seq,
            stored.MeasuredAt,
            UserTime.ToLocal(stored.MeasuredAt, timeZone),
            Math.Round((decimal)value, ValuePrecision),
            stored.IsValid);
    }
}
