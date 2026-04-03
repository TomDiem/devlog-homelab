using FluentValidation;

namespace DevLog.Application.Decisions.Commands.UpdateStatus;

public class UpdateStatusValidator : AbstractValidator<UpdateStatusCommand>
{
    public UpdateStatusValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NewStatus).IsInEnum();
        RuleFor(x => x.Reason).MaximumLength(500).When(x => x.Reason is not null);
    }
}
