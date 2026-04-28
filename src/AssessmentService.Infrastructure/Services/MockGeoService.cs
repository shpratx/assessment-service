using AssessmentService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssessmentService.Infrastructure.Services;

public class MockGeoService(ILogger<MockGeoService> logger) : IGeoService
{
    public Task<GeoResult> VerifyLocationAsync(double lat, double lng, string region, CancellationToken ct = default)
    {
        // Saudi Arabia approximate bounds: lat 16-32, lng 34-56
        var inSaudi = lat is >= 16 and <= 32 && lng is >= 34 and <= 56;
        var status = inSaudi ? "Passed" : "Failed";
        logger.LogInformation("[MockGeo] Location ({Lat},{Lng}) region {Region}: {Status}", lat, lng, region, status);
        return Task.FromResult(new GeoResult(status, region, DateTime.UtcNow));
    }
}
