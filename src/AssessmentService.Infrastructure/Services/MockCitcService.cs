using AssessmentService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssessmentService.Infrastructure.Services;

public class MockCitcService(ILogger<MockCitcService> logger) : ICitcService
{
    private static readonly HashSet<string> KnownEmployers = ["ARAMCO", "SABIC", "STC", "Ministry of Health", "Ministry of Education"];

    public Task<CitcResult> VerifyEmploymentAsync(string nationalId, string employer, CancellationToken ct = default)
    {
        var status = KnownEmployers.Contains(employer, StringComparer.OrdinalIgnoreCase) ? "Passed" : "Failed";
        logger.LogInformation("[MockCITC] Employment verification for {NationalId} at {Employer}: {Status}", nationalId, employer, status);
        return Task.FromResult(new CitcResult(status, employer, DateTime.UtcNow));
    }
}
