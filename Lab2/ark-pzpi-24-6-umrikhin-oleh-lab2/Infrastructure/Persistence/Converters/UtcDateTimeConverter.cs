using HealthGear.Application.Common.Time;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HealthGear.Infrastructure.Persistence.Converters;

/// <summary>
/// Гарантує, що всі мітки часу зберігаються та повертаються в UTC.
/// </summary>
public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            value => value.AsUtc(),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
    {
    }
}
