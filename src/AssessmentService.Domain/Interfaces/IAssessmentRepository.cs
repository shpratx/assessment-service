using AssessmentService.Domain.Entities;

namespace AssessmentService.Domain.Interfaces;

public interface IAssessmentRepository
{
    Task<AssessmentResult?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task AddAsync(AssessmentResult result, CancellationToken ct = default);
    Task UpdateAsync(AssessmentResult result, CancellationToken ct = default);
}
