using System.Linq.Expressions;
using HealthGear.Domain.Entities;

namespace HealthGear.Application.Measurements;

public record MeasurementDto(
    long Id,
    string NodeCode,
    string MetricCode,
    long Seq,
    DateTime MeasuredAt,
    decimal Value,
    bool IsValid)
{
    public static Expression<Func<Measurement, MeasurementDto>> Projection => measurement => new MeasurementDto(
        measurement.Id,
        measurement.Node.Code,
        measurement.Node.Metric.Code,
        measurement.Seq,
        measurement.MeasuredAt,
        measurement.Value,
        measurement.IsValid);
}
