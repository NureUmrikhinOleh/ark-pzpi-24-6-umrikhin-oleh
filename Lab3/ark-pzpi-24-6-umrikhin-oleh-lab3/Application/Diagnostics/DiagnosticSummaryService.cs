using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Localization;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HealthGear.Application.Diagnostics;

/// <summary>
/// Формує стислий підсумок діагностичного журналу сервісного випадку за допомогою мовної моделі.
/// Кожне твердження підсумку має посилатися на конкретні записи журналу.
/// </summary>
public class DiagnosticSummaryService(
    IAppDbContext context,
    ILanguageModelClient languageModel,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    ILogger<DiagnosticSummaryService> logger) : IDiagnosticSummaryService
{
    private const int MaxLogEntries = 200;

    public async Task<DiagnosticSummaryDto> CreateAsync(
        int serviceCaseId, CreateDiagnosticSummaryRequest request, CancellationToken cancellationToken)
    {
        var serviceCase = await context.ServiceCases
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == serviceCaseId, cancellationToken)
            ?? throw NotFoundException.For<ServiceCase>(serviceCaseId);

        var entries = await LoadLogAsync(serviceCase, request.HoursBeforeOpening, cancellationToken);
        if (entries.Count == 0)
        {
            throw new ConflictException("The diagnostic log of this service case is empty: there is nothing to summarize.");
        }

        var knownEventIds = entries.Select(e => e.EventId).ToHashSet();
        var (text, generatedBy, references) = await SummarizeAsync(entries, knownEventIds, cancellationToken);

        var summary = new DiagnosticSummary
        {
            ServiceCaseId = serviceCaseId,
            SummaryText = text,
            GeneratedBy = generatedBy,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        };

        foreach (var eventId in references)
        {
            summary.References.Add(new SummaryReference { DeviceEventId = eventId });
        }

        context.DiagnosticSummaries.Add(summary);
        await context.SaveChangesAsync(cancellationToken);

        return ToDto(summary);
    }

    public async Task<IReadOnlyList<DiagnosticSummaryDto>> GetAllAsync(
        int serviceCaseId, CancellationToken cancellationToken)
    {
        if (!await context.ServiceCases.AnyAsync(c => c.Id == serviceCaseId, cancellationToken))
        {
            throw NotFoundException.For<ServiceCase>(serviceCaseId);
        }

        var summaries = await context.DiagnosticSummaries
            .AsNoTracking()
            .Include(s => s.References)
            .Where(s => s.ServiceCaseId == serviceCaseId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);

        return summaries.Select(ToDto).ToList();
    }

    /// <summary>
    /// Спершу звертається до мовної моделі; якщо вона недоступна або відповідь не містить
    /// жодного коректного посилання на журнал, використовує резервний алгоритм.
    /// </summary>
    private async Task<(string Text, string GeneratedBy, IReadOnlyList<long> References)> SummarizeAsync(
        IReadOnlyList<DiagnosticLogEntry> entries, IReadOnlySet<long> knownEventIds, CancellationToken cancellationToken)
    {
        if (languageModel.IsConfigured)
        {
            try
            {
                var text = (await languageModel.GenerateAsync(BuildPrompt(entries), cancellationToken)).Trim();
                var references = SummaryReferenceParser.Parse(text, knownEventIds);

                if (references.Count > 0)
                {
                    return (text, languageModel.ModelName, references);
                }

                logger.LogWarning("Language model summary has no valid log references and was rejected");
            }
            catch (LanguageModelUnavailableException exception)
            {
                logger.LogWarning(exception, "Language model is unavailable, using the rule-based summary");
            }
        }

        var fallbackText = RuleBasedSummaryWriter.Write(entries, currentUser.Language);
        return (fallbackText, RuleBasedSummaryWriter.GeneratorName, SummaryReferenceParser.Parse(fallbackText, knownEventIds));
    }

    private string BuildPrompt(IReadOnlyList<DiagnosticLogEntry> entries)
    {
        var language = currentUser.Language == SupportedLanguages.English ? "English" : "Ukrainian";
        var log = string.Join('\n', entries.Select(e => e.ToLogLine()));

        return $"""
            You assist a service engineer who repairs electronic equipment.
            Summarize the technical state of the device using ONLY the diagnostic log below.
            Rules:
            - Every statement must cite the log entries it is based on, in the form [E<id>], for example [E12].
            - Do not invent facts that are not in the log.
            - Do not name a definitive root cause; describe the observed symptoms, their timing and severity.
            - Answer in {language}, plain text, at most 120 words.

            Diagnostic log:
            {log}
            """;
    }

    private async Task<IReadOnlyList<DiagnosticLogEntry>> LoadLogAsync(
        ServiceCase serviceCase, int hoursBeforeOpening, CancellationToken cancellationToken)
    {
        var fromUtc = serviceCase.OpenedAt.AddHours(-hoursBeforeOpening);
        var toUtc = serviceCase.ClosedAt ?? timeProvider.GetUtcNow().UtcDateTime;

        return await context.DeviceEvents
            .AsNoTracking()
            .Where(e => e.ServiceCaseId == serviceCase.Id
                        || (e.DeviceId == serviceCase.DeviceId && e.StartedAt >= fromUtc && e.StartedAt <= toUtc))
            .OrderBy(e => e.StartedAt)
            .Take(MaxLogEntries)
            .Select(e => new DiagnosticLogEntry(
                e.Id,
                e.EventType,
                e.Severity,
                e.Rule == null ? null : e.Rule.Metric.Code,
                e.StartedAt,
                e.EndedAt))
            .ToListAsync(cancellationToken);
    }

    private static DiagnosticSummaryDto ToDto(DiagnosticSummary summary)
    {
        return new DiagnosticSummaryDto(
            summary.Id,
            summary.ServiceCaseId,
            summary.SummaryText,
            summary.GeneratedBy,
            summary.CreatedAt,
            summary.References.Select(r => r.DeviceEventId).ToList());
    }
}
