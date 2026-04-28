namespace AssessmentService.Application.DTOs;

public record AssessmentResultDto(
    Guid Id,
    Guid ApplicationId,
    CitcVerificationDto CitcVerification,
    GeoVerificationDto GeoVerification,
    SimahCheckDto SimahCheck,
    DecisionDto Decision,
    DateTime CreatedAt);

public record CitcVerificationDto(string Status, DateTime? VerifiedAt);
public record GeoVerificationDto(string Status, DateTime? VerifiedAt);
public record SimahCheckDto(int? Score, decimal? Dbr, DateTime? CheckedAt);
public record DecisionDto(string? Outcome, string? Reason, decimal? ApprovedAmount, DateTime? DecidedAt);
