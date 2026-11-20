namespace HealthGear.Application.Telemetry;

/// <summary>
/// Результат обробки пакета телеметрії.
/// </summary>
/// <param name="AcceptedCount">Кількість збережених відліків.</param>
/// <param name="RejectedCount">Кількість відхилених відліків.</param>
/// <param name="Errors">Причини відхилення із номером відліку в пакеті.</param>
public record TelemetryResultDto(int AcceptedCount, int RejectedCount, IReadOnlyList<string> Errors);
