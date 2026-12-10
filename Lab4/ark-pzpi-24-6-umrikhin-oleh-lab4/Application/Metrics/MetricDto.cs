using HealthGear.Domain.Entities;

namespace HealthGear.Application.Metrics;

/// <summary>
/// Вимірювана величина в довіднику метрик.
/// </summary>
/// <param name="Id">Ідентифікатор метрики.</param>
/// <param name="Code">Унікальний код, наприклад <c>TEMP</c>.</param>
/// <param name="Name">Назва величини.</param>
/// <param name="Unit">Одиниця виміру, в якій зберігаються значення.</param>
public record MetricDto(int Id, string Code, string Name, string Unit)
{
    public static MetricDto FromEntity(Metric metric)
    {
        return new MetricDto(metric.Id, metric.Code, metric.Name, metric.Unit);
    }
}
