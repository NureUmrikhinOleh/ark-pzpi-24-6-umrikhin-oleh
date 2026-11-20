using HealthGear.Domain.Enums;

namespace HealthGear.Application.Devices;

public record DeviceFilter
{
    public int? CompanyId { get; init; }

    public ConnectionStatus? Status { get; init; }

    /// <summary>Чи включати деактивовані пристрої.</summary>
    public bool IncludeInactive { get; init; }
}
