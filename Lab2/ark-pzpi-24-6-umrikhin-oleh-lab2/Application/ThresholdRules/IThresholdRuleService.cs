namespace HealthGear.Application.ThresholdRules;

public interface IThresholdRuleService
{
    Task<IReadOnlyList<ThresholdRuleDto>> GetAllAsync(ThresholdRuleFilter filter, CancellationToken cancellationToken);

    Task<ThresholdRuleDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ThresholdRuleDto> CreateAsync(SaveThresholdRuleRequest request, CancellationToken cancellationToken);

    Task<ThresholdRuleDto> UpdateAsync(int id, SaveThresholdRuleRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
