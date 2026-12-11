namespace HealthGear.Application.Telemetry;

/// <summary>
/// Порогове правило, застосоване до конкретного вузла вимірювання пристрою.
/// </summary>
/// <param name="NodeCode">Код вузла, за яким пристрій адресує відліки (наприклад, <c>T1</c>).</param>
/// <param name="MetricCode">Код метрики вузла (наприклад, <c>TEMP</c>).</param>
/// <param name="WarningValue">Поріг попередження.</param>
/// <param name="CriticalValue">Критичний поріг; якщо він менший за поріг попередження, контролюється зниження величини.</param>
/// <param name="DurationSec">Мінімальна тривалість виходу за поріг, після якої сервер відкриває подію, с.</param>
/// <param name="Hysteresis">Гістерезис в одиницях метрики.</param>
public record NodeThresholdDto(
    string NodeCode,
    string MetricCode,
    decimal WarningValue,
    decimal CriticalValue,
    int DurationSec,
    decimal Hysteresis);
