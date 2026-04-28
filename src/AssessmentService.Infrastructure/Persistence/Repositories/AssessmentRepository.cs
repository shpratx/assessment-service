using AssessmentService.Domain.Entities;
using AssessmentService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssessmentService.Infrastructure.Persistence.Repositories;

public class AssessmentRepository(AssessmentDbContext db) : IAssessmentRepository
{
    public async Task<AssessmentResult?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default) =>
        await db.AssessmentResults.FirstOrDefaultAsync(a => a.ApplicationId == applicationId, ct);

    public async Task AddAsync(AssessmentResult result, CancellationToken ct = default)
    {
        await db.AssessmentResults.AddAsync(result, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(AssessmentResult result, CancellationToken ct = default)
    {
        result.UpdatedAt = DateTime.UtcNow;
        db.AssessmentResults.Update(result);
        await db.SaveChangesAsync(ct);
    }
}
