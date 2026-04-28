using AssessmentService.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AssessmentService.Api.Controllers;

[ApiController]
[Route("applications")]
public class AssessmentController(IMediator mediator) : ControllerBase
{
    [HttpPost("{applicationId:guid}/assess")]
    public async Task<IActionResult> Assess(Guid applicationId, [FromBody] AssessRequest request, CancellationToken ct)
    {
        var command = new AssessApplicationCommand(
            applicationId,
            request.NationalId,
            request.Employer,
            request.Latitude,
            request.Longitude,
            request.Region,
            request.MonthlyIncome);

        var result = await mediator.Send(command, ct);
        return Ok(new { data = result });
    }
}

public record AssessRequest(
    string NationalId = "",
    string Employer = "",
    double Latitude = 0,
    double Longitude = 0,
    string Region = "",
    decimal MonthlyIncome = 0);
