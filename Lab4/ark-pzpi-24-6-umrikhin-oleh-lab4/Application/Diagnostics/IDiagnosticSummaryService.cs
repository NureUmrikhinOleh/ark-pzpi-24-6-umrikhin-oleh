namespace HealthGear.Application.Diagnostics;

/// <summary>
/// Підсумки діагностичного журналу сервісного випадку.
/// </summary>
public interface IDiagnosticSummaryService
{
    Task<DiagnosticSummaryDto> CreateAsync(
        int serviceCaseId, CreateDiagnosticSummaryRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<DiagnosticSummaryDto>> GetAllAsync(int serviceCaseId, CancellationToken cancellationToken);
}
