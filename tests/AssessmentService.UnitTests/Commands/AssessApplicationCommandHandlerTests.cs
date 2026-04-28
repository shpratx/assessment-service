using AssessmentService.Application.Commands;
using AssessmentService.Domain.Entities;
using AssessmentService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace AssessmentService.UnitTests.Commands;

public class AssessApplicationCommandHandlerTests
{
    private readonly IAssessmentRepository _repo = Substitute.For<IAssessmentRepository>();
    private readonly ICitcService _citc = Substitute.For<ICitcService>();
    private readonly IGeoService _geo = Substitute.For<IGeoService>();
    private readonly ISimahService _simah = Substitute.For<ISimahService>();
    private readonly AssessApplicationCommandHandler _handler;

    public AssessApplicationCommandHandlerTests()
    {
        _handler = new AssessApplicationCommandHandler(_repo, _citc, _geo, _simah);
    }

    private void SetupDefaults(string citcStatus = "Passed", string geoStatus = "Passed", int simahScore = 650, decimal dbr = 25m)
    {
        _citc.VerifyEmploymentAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new CitcResult(citcStatus, "ARAMCO", DateTime.UtcNow));
        _geo.VerifyLocationAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new GeoResult(geoStatus, "Riyadh", DateTime.UtcNow));
        _simah.CheckCreditAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new SimahResult(simahScore, dbr, DateTime.UtcNow));
    }

    [Fact]
    public async Task AllChecksPassed_ReturnsApproved()
    {
        SetupDefaults();
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "ARAMCO", 24.7, 46.7, "Riyadh", 15000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Approved");
        result.Decision.ApprovedAmount.Should().Be(15000m);
        await _repo.Received(1).AddAsync(Arg.Any<AssessmentResult>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CitcFailed_ReturnsReferred()
    {
        SetupDefaults(citcStatus: "Failed");
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "Unknown", 24.7, 46.7, "Riyadh", 15000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Referred");
        result.Decision.Reason.Should().Contain("failed");
    }

    [Fact]
    public async Task SimahBelow500_ReturnsDeclined()
    {
        SetupDefaults(simahScore: 400);
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "ARAMCO", 24.7, 46.7, "Riyadh", 15000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Declined");
        result.Decision.Reason.Should().Contain("score");
    }

    [Fact]
    public async Task DbrAbove33_ReturnsDeclined()
    {
        SetupDefaults(dbr: 40m);
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "ARAMCO", 24.7, 46.7, "Riyadh", 15000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Declined");
        result.Decision.Reason.Should().Contain("Debt burden");
    }

    [Fact]
    public async Task IncomeBelow4000_ReturnsDeclined()
    {
        SetupDefaults();
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "ARAMCO", 24.7, 46.7, "Riyadh", 3000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Declined");
        result.Decision.Reason.Should().Contain("minimum");
    }

    [Fact]
    public async Task HighIncome_CappedAt30000()
    {
        SetupDefaults();
        var command = new AssessApplicationCommand(Guid.NewGuid(), "1234567890", "ARAMCO", 24.7, 46.7, "Riyadh", 50000m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Decision.Outcome.Should().Be("Approved");
        result.Decision.ApprovedAmount.Should().Be(30000m);
    }
}
