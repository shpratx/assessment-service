namespace AssessmentService.Domain.Interfaces;

public record SimahResult(int Score, decimal Dbr, DateTime CheckedAt);

public interface ISimahService
{
    Task<SimahResult> CheckCreditAsync(string nationalId, CancellationToken ct = default);
}
