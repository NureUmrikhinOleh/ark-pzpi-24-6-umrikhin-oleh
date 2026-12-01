namespace HealthGear.Application.Metrics;

public interface IMetricService
{
    Task<IReadOnlyList<MetricDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.NotFoundException">Метрику не знайдено.</exception>
    Task<MetricDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <exception cref="Common.Exceptions.ConflictException">Метрика з таким кодом уже існує.</exception>
    Task<MetricDto> CreateAsync(CreateMetricRequest request, CancellationToken cancellationToken);
}
