using HealthGear.Domain.Enums;

namespace HealthGear.Application.Analytics;

/// <param name="Mode">Робочий режим.</param>
/// <param name="Hours">Тривалість роботи в режимі за період.</param>
/// <param name="Percent">Частка періоду в цьому режимі.</param>
public record ModeShareDto(OperatingMode Mode, double Hours, double Percent);
