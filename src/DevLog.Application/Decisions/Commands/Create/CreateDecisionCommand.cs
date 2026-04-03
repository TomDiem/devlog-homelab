using DevLog.Domain.Entities;
using DevLog.Domain.Interfaces;
using MediatR;

namespace DevLog.Application.Decisions.Commands.Create;

public record CreateDecisionCommand(
    string Title,
    string Context,
    string Rationale,
    string Project,
    List<string> Tags) : IRequest<DecisionResponse>;

public class CreateDecisionHandler(IDecisionRepository repo)
    : IRequestHandler<CreateDecisionCommand, DecisionResponse>
{
    public async Task<DecisionResponse> Handle(CreateDecisionCommand request, CancellationToken cancellationToken)
    {
        var decision = Decision.Create(
            request.Title,
            request.Context,
            request.Rationale,
            request.Project,
            request.Tags);

        await repo.AddAsync(decision, cancellationToken);

        return decision.ToResponse();
    }
}
