namespace HealthGear.Domain.Entities;

public class ComponentReplacement
{
    public int Id { get; set; }
    public int ServiceCaseId { get; set; }
    public int OldComponentId { get; set; }
    public int NewComponentId { get; set; }
    public DateTime ReplacedAt { get; set; }
    public string? Note { get; set; }
    public ServiceCase ServiceCase { get; set; } = null!;
    public Component OldComponent { get; set; } = null!;
    public Component NewComponent { get; set; } = null!;
}
