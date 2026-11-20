using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.ThresholdRules;

public class ThresholdRuleService(IAppDbContext context) : IThresholdRuleService
{
    public async Task<IReadOnlyList<ThresholdRuleDto>> GetAllAsync(
        ThresholdRuleFilter filter, CancellationToken cancellationToken)
    {
        var query = context.ThresholdRules.AsNoTracking();

        if (filter.DeviceTypeId is not null)
        {
            query = query.Where(r => r.DeviceTypeId == filter.DeviceTypeId);
        }

        if (filter.MetricId is not null)
        {
            query = query.Where(r => r.MetricId == filter.MetricId);
        }

        return await query
            .OrderBy(r => r.DeviceType.Name)
            .ThenBy(r => r.Metric.Code)
            .Select(ThresholdRuleDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<ThresholdRuleDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await context.ThresholdRules
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(ThresholdRuleDto.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For<ThresholdRule>(id);
    }

    public async Task<ThresholdRuleDto> CreateAsync(SaveThresholdRuleRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request, existingRuleId: null, cancellationToken);

        var rule = new ThresholdRule();
        ApplyRequest(rule, request);

        context.ThresholdRules.Add(rule);
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(rule.Id, cancellationToken);
    }

    public async Task<ThresholdRuleDto> UpdateAsync(
        int id, SaveThresholdRuleRequest request, CancellationToken cancellationToken)
    {
        var rule = await FindAsync(id, cancellationToken);
        await ValidateAsync(request, id, cancellationToken);

        ApplyRequest(rule, request);
        await context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var rule = await FindAsync(id, cancellationToken);

        // Події, зафіксовані за цим правилом, зберігаються: зовнішній ключ RuleId стає NULL.
        context.ThresholdRules.Remove(rule);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<ThresholdRule> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.ThresholdRules.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw NotFoundException.For<ThresholdRule>(id);
    }

    private async Task ValidateAsync(
        SaveThresholdRuleRequest request, int? existingRuleId, CancellationToken cancellationToken)
    {
        if (request.WarningValue == request.CriticalValue)
        {
            throw new ValidationException("Warning and critical values must differ.");
        }

        if (!await context.DeviceTypes.AnyAsync(t => t.Id == request.DeviceTypeId, cancellationToken))
        {
            throw new ValidationException($"Device type with id '{request.DeviceTypeId}' does not exist.");
        }

        if (!await context.Metrics.AnyAsync(m => m.Id == request.MetricId, cancellationToken))
        {
            throw new ValidationException($"Metric with id '{request.MetricId}' does not exist.");
        }

        var isDuplicate = await context.ThresholdRules.AnyAsync(
            r => r.DeviceTypeId == request.DeviceTypeId && r.MetricId == request.MetricId && r.Id != existingRuleId,
            cancellationToken);

        if (isDuplicate)
        {
            throw new ConflictException("A rule for this device type and metric already exists.");
        }
    }

    private static void ApplyRequest(ThresholdRule rule, SaveThresholdRuleRequest request)
    {
        rule.DeviceTypeId = request.DeviceTypeId;
        rule.MetricId = request.MetricId;
        rule.WarningValue = request.WarningValue;
        rule.CriticalValue = request.CriticalValue;
        rule.DurationSec = request.DurationSec;
        rule.Hysteresis = request.Hysteresis;
        rule.IsEnabled = request.IsEnabled;
    }
}
