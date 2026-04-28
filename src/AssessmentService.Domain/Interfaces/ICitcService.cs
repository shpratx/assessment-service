namespace AssessmentService.Domain.Interfaces;

public record CitcResult(string Status, string? Employer, DateTime VerifiedAt);

public interface ICitcService
{
    Task<CitcResult> VerifyEmploymentAsync(string nationalId, string employer, CancellationToken ct = default);
}
