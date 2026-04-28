using AssessmentService.Application.DTOs;
using AssessmentService.Domain.Entities;
using AssessmentService.Domain.Interfaces;
using MediatR;

namespace AssessmentService.Application.Commands;

public record AssessApplicationCommand(
    Guid ApplicationId,
    string NationalId = "",
    string Employer = "",
    double Latitude = 0,
    double Longitude = 0,
    string Region = "",
    decimal MonthlyIncome = 0) : IRequest<AssessmentResultDto>;

public class AssessApplicationCommandHandler(
    IAssessmentRepository repository,
    ICitcService citcService,
    IGeoService geoService,
    ISimahService simahService) : IRequestHandler<AssessApplicationCommand, AssessmentResultDto>
{
    public async Task<AssessmentResultDto> Handle(AssessApplicationCommand request, CancellationToken ct)
    {
        var assessment = new AssessmentResult { ApplicationId = request.ApplicationId };

        // 1. CITC check
        var citc = await citcService.VerifyEmploymentAsync(request.NationalId, request.Employer, ct);
        assessment.CitcStatus = citc.Status;
        assessment.CitcVerifiedAt = citc.VerifiedAt;

        // 2. Geo check
        var geo = await geoService.VerifyLocationAsync(request.Latitude, request.Longitude, request.Region, ct);
        assessment.GeoStatus = geo.Status;
        assessment.GeoVerifiedAt = geo.VerifiedAt;

        // 3. SIMAH check
        var simah = await simahService.CheckCreditAsync(request.NationalId, ct);
        assessment.SimahScore = simah.Score;
        assessment.SimahDbr = simah.Dbr;
        assessment.SimahCheckedAt = simah.CheckedAt;

        // 4. Decision Engine
        RunDecisionEngine(assessment, request.MonthlyIncome);

        await repository.AddAsync(assessment, ct);

        return MapToDto(assessment);
    }

    private static void RunDecisionEngine(AssessmentResult a, decimal income)
    {
        if (a.CitcStatus == "Failed" || a.GeoStatus == "Failed")
        {
            a.DeDecision = "Referred";
            a.DeReason = "Verification check failed";
        }
        else if (a.SimahScore < 500)
        {
            a.DeDecision = "Declined";
            a.DeReason = "Credit score below threshold";
        }
        else if (a.SimahDbr > 33m)
        {
            a.DeDecision = "Declined";
            a.DeReason = "Debt burden ratio exceeds 33%";
        }
        else
        {
            var approved = Math.Min(income, 30000m);
            if (approved < 4000m)
            {
                a.DeDecision = "Declined";
                a.DeReason = "Approved amount below minimum threshold";
            }
            else
            {
                a.DeDecision = "Approved";
                a.DeReason = "All checks passed";
                a.ApprovedAmount = approved;
            }
        }

        a.DecidedAt = DateTime.UtcNow;
    }

    private static AssessmentResultDto MapToDto(AssessmentResult a) => new(
        a.Id,
        a.ApplicationId,
        new CitcVerificationDto(a.CitcStatus, a.CitcVerifiedAt),
        new GeoVerificationDto(a.GeoStatus, a.GeoVerifiedAt),
        new SimahCheckDto(a.SimahScore, a.SimahDbr, a.SimahCheckedAt),
        new DecisionDto(a.DeDecision, a.DeReason, a.ApprovedAmount, a.DecidedAt),
        a.CreatedAt);
}
