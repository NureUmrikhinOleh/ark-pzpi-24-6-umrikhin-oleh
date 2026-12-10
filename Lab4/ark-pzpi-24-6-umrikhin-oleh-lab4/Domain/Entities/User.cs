using HealthGear.Domain.Enums;

namespace HealthGear.Domain.Entities;
public class User
{
    public int Id { get; set; }
    /// <summary>
    /// Компанія представника клієнта; для персоналу сервісного центру — <c>null</c>.
    /// </summary>
    public int? CompanyId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserType Type { get; set; }
    public UserRole Role { get; set; }
    public string TimeZone { get; set; } = "UTC";

    /// <summary>Мова інтерфейсу та повідомлень сервера: <c>uk</c> або <c>en</c>.</summary>
    public string Language { get; set; } = "uk";

    public UnitSystem UnitSystem { get; set; } = UnitSystem.Metric;
    public bool IsBlocked { get; set; }
    public Company? Company { get; set; }
    public ICollection<ServiceCase> AssignedServiceCases { get; } = new List<ServiceCase>();
}
