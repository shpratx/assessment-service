namespace AssessmentService.Domain.Entities;

public class AssessmentResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public string CitcStatus { get; set; } = "Pending";
    public DateTime? CitcVerifiedAt { get; set; }
    public string GeoStatus { get; set; } = "Pending";
    public DateTime? GeoVerifiedAt { get; set; }
    public int? SimahScore { get; set; }
    public decimal? SimahDbr { get; set; }
    public DateTime? SimahCheckedAt { get; set; }
    public string? DeDecision { get; set; }
    public string? DeReason { get; set; }
    public decimal? ApprovedAmount { get; set; }
    public DateTime? DecidedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
