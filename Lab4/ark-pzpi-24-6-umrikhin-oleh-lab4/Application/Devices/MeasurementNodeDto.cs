using System.Linq.Expressions;
using HealthGear.Domain.Entities;

namespace HealthGear.Application.Devices;

public record MeasurementNodeDto(int Id, string Code, int MetricId, string MetricCode, string Unit)
{
    public static Expression<Func<MeasurementNode, MeasurementNodeDto>> Projection => node => new MeasurementNodeDto(
        node.Id,
        node.Code,
        node.MetricId,
        node.Metric.Code,
        node.Metric.Unit);
}
