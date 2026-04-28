using AssessmentService.Application.Commands;
using FluentValidation;

namespace AssessmentService.Application.Validators;

public class AssessApplicationCommandValidator : AbstractValidator<AssessApplicationCommand>
{
    public AssessApplicationCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
    }
}
