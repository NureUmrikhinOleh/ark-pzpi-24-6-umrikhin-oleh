namespace HealthGear.Domain.Entities;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public ICollection<User> Users { get; } = new List<User>();
    public ICollection<Device> Devices { get; } = new List<Device>();
}
