using DevLog.Domain.Enums;
using DevLog.Domain.Interfaces;
using MediatR;

namespace DevLog.Application.Decisions.Queries.List;

public record ListDecisionsQuery(
    DecisionStatus? Status = null,
    string? Tag = null,
    string? Project = null) : IRequest<IReadOnlyList<DecisionResponse>>;

public class ListDecisionsHandler(IDecisionRepository repo)
    : IRequestHandler<ListDecisionsQuery, IReadOnlyList<DecisionResponse>>
{
    public async Task<IReadOnlyList<DecisionResponse>> Handle(
        ListDecisionsQuery request,
        CancellationToken cancellationToken)
    {
        var decisions = await repo.ListAsync(request.Status, request.Tag, request.Project, cancellationToken);
        return decisions.Select(d => d.ToResponse()).ToList();
    }
}
