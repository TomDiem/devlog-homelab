using DevLog.Domain.Enums;
using DevLog.Domain.Interfaces;
using MediatR;

namespace DevLog.Application.Decisions.Commands.UpdateStatus;

public record UpdateStatusCommand(
    Guid Id,
    DecisionStatus NewStatus,
    string? Reason) : IRequest<DecisionResponse>;

public class UpdateStatusHandler(IDecisionRepository repo)
    : IRequestHandler<UpdateStatusCommand, DecisionResponse>
{
    public async Task<DecisionResponse> Handle(UpdateStatusCommand request, CancellationToken cancellationToken)
    {
        var decision = await repo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Decision {request.Id} not found.");

        var result = decision.TransitionTo(request.NewStatus, request.Reason);
        if (result.IsFailure)
            throw new InvalidOperationException(result.Error);

        await repo.UpdateAsync(decision, cancellationToken);

        return decision.ToResponse();
    }
}
