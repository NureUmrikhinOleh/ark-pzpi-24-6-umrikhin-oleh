namespace HealthGear.Application.Common.Time;

/// <summary>
/// Переведення моментів часу з UTC у місцевий час користувача.
/// </summary>
public static class UserTime
{
    /// <summary>
    /// Повертає момент часу зі зміщенням часового поясу користувача (з урахуванням літнього часу).
    /// Невідомий часовий пояс трактується як UTC.
    /// </summary>
    public static DateTimeOffset ToLocal(DateTime utc, string timeZoneId)
    {
        var timeZone = TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var found) ? found : TimeZoneInfo.Utc;
        return TimeZoneInfo.ConvertTime(new DateTimeOffset(utc.AsUtc()), timeZone);
    }
}
