using HealthGear.Application.Common.Models;

namespace HealthGear.Application.Measurements;

public interface IMeasurementService
{
    Task<PagedResult<MeasurementDto>> GetSeriesAsync(
        int deviceId, MeasurementQuery query, CancellationToken cancellationToken);
}
