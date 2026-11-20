namespace HealthGear.Application.ServiceCases;

public record AssignEngineerRequest
{
    /// <summary>Ідентифікатор інженера; <c>null</c> знімає призначення.</summary>
    /// <example>1</example>
    public int? EngineerId { get; init; }
}
