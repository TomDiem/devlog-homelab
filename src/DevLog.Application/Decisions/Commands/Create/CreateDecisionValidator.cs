using FluentValidation;

namespace DevLog.Application.Decisions.Commands.Create;

public class CreateDecisionValidator : AbstractValidator<CreateDecisionCommand>
{
    public CreateDecisionValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Context).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Rationale).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Project).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Tags).NotNull();
    }
}
