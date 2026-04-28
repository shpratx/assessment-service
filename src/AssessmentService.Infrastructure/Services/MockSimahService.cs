using AssessmentService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssessmentService.Infrastructure.Services;

public class MockSimahService(ILogger<MockSimahService> logger) : ISimahService
{
    public Task<SimahResult> CheckCreditAsync(string nationalId, CancellationToken ct = default)
    {
        logger.LogInformation("[MockSIMAH] Credit check for {NationalId}: Score=650, DBR=25%", nationalId);
        return Task.FromResult(new SimahResult(650, 25m, DateTime.UtcNow));
    }
}
