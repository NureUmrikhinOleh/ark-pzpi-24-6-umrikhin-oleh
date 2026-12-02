using System.Globalization;
using System.Text;
using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Time;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Administration;

public class DataExportService(IAppDbContext context, TimeProvider timeProvider) : IDataExportService
{
    private const char Separator = ',';
    private static readonly TimeSpan DefaultPeriod = TimeSpan.FromDays(7);

    public async Task<byte[]> ExportMeasurementsCsvAsync(MeasurementExportQuery query, CancellationToken cancellationToken)
    {
        if (!await context.Devices.AnyAsync(d => d.Id == query.DeviceId, cancellationToken))
        {
            throw NotFoundException.For<Device>(query.DeviceId);
        }

        var toUtc = query.To?.AsUtc() ?? timeProvider.GetUtcNow().UtcDateTime;
        var fromUtc = query.From?.AsUtc() ?? toUtc - DefaultPeriod;
        if (fromUtc >= toUtc)
        {
            throw new ValidationException("Parameter 'from' must be earlier than 'to'.");
        }

        var rows = await context.Measurements
            .AsNoTracking()
            .Where(m => m.Node.DeviceId == query.DeviceId && m.MeasuredAt >= fromUtc && m.MeasuredAt < toUtc)
            .OrderBy(m => m.MeasuredAt)
            .ThenBy(m => m.Node.Code)
            .Select(m => new { m.MeasuredAt, m.Node.Code, MetricCode = m.Node.Metric.Code, m.Node.Metric.Unit, m.Seq, m.Value, m.IsValid })
            .ToListAsync(cancellationToken);

        // Інваріантна культура: крапка як десятковий роздільник незалежно від мови сервера,
        // щоб файл однаково читався в Excel, Python чи іншій системі.
        var csv = new StringBuilder();
        csv.AppendLine("measured_at_utc,node_code,metric_code,unit,seq,value,is_valid");
        foreach (var row in rows)
        {
            csv.Append(row.MeasuredAt.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)).Append(Separator)
                .Append(row.Code).Append(Separator)
                .Append(row.MetricCode).Append(Separator)
                .Append(row.Unit).Append(Separator)
                .Append(row.Seq.ToString(CultureInfo.InvariantCulture)).Append(Separator)
                .Append(row.Value.ToString(CultureInfo.InvariantCulture)).Append(Separator)
                .AppendLine(row.IsValid ? "true" : "false");
        }

        // Мітка порядку байтів потрібна, щоб Excel розпізнав UTF-8 (символ °C у колонці одиниць).
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }
}
