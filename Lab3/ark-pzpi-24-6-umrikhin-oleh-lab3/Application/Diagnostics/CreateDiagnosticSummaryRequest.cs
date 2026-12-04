using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Diagnostics;

public record CreateDiagnosticSummaryRequest
{
    /// <summary>Скільки годин журналу до відкриття випадку включити в аналіз.</summary>
    /// <example>48</example>
    [Range(1, 24 * 30)]
    public int HoursBeforeOpening { get; init; } = 48;
}
