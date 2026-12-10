using System.Globalization;
using System.Text.RegularExpressions;

namespace HealthGear.Application.Diagnostics;

/// <summary>
/// Виділяє з тексту підсумку посилання виду <c>[E123]</c> на записи журналу.
/// </summary>
public static partial class SummaryReferenceParser
{
    /// <summary>
    /// Повертає ідентифікатори подій, на які посилається текст, лише з числа наданих моделі.
    /// Посилання на неіснуючі записи відкидаються: висновок має спиратися на реальний журнал.
    /// </summary>
    public static IReadOnlyList<long> Parse(string text, IReadOnlySet<long> knownEventIds)
    {
        return ReferencePattern()
            .Matches(text)
            .Select(m => long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture))
            .Where(knownEventIds.Contains)
            .Distinct()
            .ToList();
    }

    [GeneratedRegex(@"\[E(\d{1,18})\]")]
    private static partial Regex ReferencePattern();
}
