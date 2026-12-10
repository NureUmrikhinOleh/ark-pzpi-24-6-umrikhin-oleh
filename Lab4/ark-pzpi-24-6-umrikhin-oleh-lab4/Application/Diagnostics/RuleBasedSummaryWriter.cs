using System.Text;
using HealthGear.Application.Common.Localization;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Diagnostics;

/// <summary>
/// Резервний алгоритм підсумку журналу, коли мовна модель недоступна:
/// статистика подій із посиланнями на записи, без припущень про причину несправності.
/// </summary>
public static class RuleBasedSummaryWriter
{
    public const string GeneratorName = "rule-based";

    private const int MaxListedReferences = 5;

    public static string Write(IReadOnlyList<DiagnosticLogEntry> entries, string language)
    {
        var isEnglish = language == SupportedLanguages.English;
        var anomalies = entries.Where(e => e.EventType == DeviceEventType.Anomaly).ToList();
        var critical = anomalies.Where(e => e.Severity == EventSeverity.Critical).ToList();
        var connectionLosses = entries.Where(e => e.EventType == DeviceEventType.ConnectionLost).ToList();

        var text = new StringBuilder();
        text.Append(isEnglish
            ? $"Events in the log: {entries.Count}. Anomalies: {anomalies.Count}, critical: {critical.Count} {References(critical)}. Connection losses: {connectionLosses.Count} {References(connectionLosses)}."
            : $"Подій у журналі: {entries.Count}. Аномалій: {anomalies.Count}, з них критичних: {critical.Count} {References(critical)}. Втрат зв'язку: {connectionLosses.Count} {References(connectionLosses)}.");

        var longest = anomalies.Where(e => e.Duration is not null).MaxBy(e => e.Duration);
        if (longest is not null)
        {
            var minutes = Math.Round(longest.Duration!.Value.TotalMinutes, 1);
            text.Append(isEnglish
                ? $" The longest anomaly ({longest.MetricCode}) lasted {minutes} min {longest.Reference}."
                : $" Найтриваліша аномалія ({longest.MetricCode}) тривала {minutes} хв {longest.Reference}.");
        }

        var ongoing = anomalies.Where(e => e.EndedAt is null).ToList();
        if (ongoing.Count > 0)
        {
            text.Append(isEnglish
                ? $" Still active: {References(ongoing)}."
                : $" Досі тривають: {References(ongoing)}.");
        }

        text.Append(isEnglish
            ? " The root cause must be confirmed by a service engineer."
            : " Остаточну причину несправності має встановити сервісний інженер.");

        return text.ToString();
    }

    private static string References(IEnumerable<DiagnosticLogEntry> entries)
    {
        return string.Concat(entries.Take(MaxListedReferences).Select(e => e.Reference));
    }
}
