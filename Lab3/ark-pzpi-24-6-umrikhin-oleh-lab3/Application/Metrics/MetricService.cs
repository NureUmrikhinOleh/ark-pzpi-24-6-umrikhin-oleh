using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Metrics;

public class MetricService(IAppDbContext context) : IMetricService
{
    public async Task<IReadOnlyList<MetricDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var metrics = await context.Metrics
            .AsNoTracking()
            .OrderBy(m => m.Code)
            .ToListAsync(cancellationToken);

        return metrics.Select(MetricDto.FromEntity).ToList();
    }

    public async Task<MetricDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var metric = await context.Metrics
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken)
            ?? throw NotFoundException.For<Metric>(id);

        return MetricDto.FromEntity(metric);
    }

    public async Task<MetricDto> CreateAsync(CreateMetricRequest request, CancellationToken cancellationToken)
    {
        // Код нормалізується, щоб «temp» і «TEMP» не стали двома різними метриками.
        var code = request.Code.Trim().ToUpperInvariant();

        if (await context.Metrics.AnyAsync(m => m.Code == code, cancellationToken))
        {
            throw new ConflictException($"Metric with code '{code}' already exists.");
        }

        var metric = new Metric
        {
            Code = code,
            Name = request.Name.Trim(),
            Unit = request.Unit.Trim()
        };

        context.Metrics.Add(metric);
        await context.SaveChangesAsync(cancellationToken);

        return MetricDto.FromEntity(metric);
    }
}
