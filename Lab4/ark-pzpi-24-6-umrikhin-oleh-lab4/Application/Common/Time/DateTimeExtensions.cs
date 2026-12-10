namespace HealthGear.Application.Common.Time;

public static class DateTimeExtensions
{
    /// <summary>
    /// Приводить мітку часу до UTC. Значення без указаного часового поясу вважаються UTC,
    /// оскільки сервер і IoT-пристрої обмінюються часом лише в UTC.
    /// </summary>
    public static DateTime AsUtc(this DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
