namespace HealthGear.Application.Diagnostics;

/// <param name="Id">Ідентифікатор підсумку.</param>
/// <param name="ServiceCaseId">Сервісний випадок, до якого належить підсумок.</param>
/// <param name="SummaryText">Текст підсумку з посиланнями виду [E123] на події журналу.</param>
/// <param name="GeneratedBy">Модель, яка сформувала текст, або <c>rule-based</c> для резервного алгоритму.</param>
/// <param name="CreatedAt">Момент створення (UTC).</param>
/// <param name="ReferencedEventIds">Події журналу, на які посилається підсумок.</param>
public record DiagnosticSummaryDto(
    int Id,
    int ServiceCaseId,
    string SummaryText,
    string GeneratedBy,
    DateTime CreatedAt,
    IReadOnlyList<long> ReferencedEventIds);
