using HealthGear.Domain.Enums;

namespace HealthGear.Application.Monitoring;

public record ModeIntervalDto(long Id, OperatingMode Mode, DateTime StartedAt, DateTime? EndedAt);
