namespace HealthGear.Application.Administration;

/// <param name="DeletedMeasurements">Кількість видалених вимірювань.</param>
/// <param name="OlderThan">Межа: видалено вимірювання, старші за цей момент (UTC).</param>
public record CleanupResultDto(int DeletedMeasurements, DateTime OlderThan);
