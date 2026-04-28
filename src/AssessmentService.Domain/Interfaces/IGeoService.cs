namespace AssessmentService.Domain.Interfaces;

public record GeoResult(string Status, string? Region, DateTime VerifiedAt);

public interface IGeoService
{
    Task<GeoResult> VerifyLocationAsync(double lat, double lng, string region, CancellationToken ct = default);
}
