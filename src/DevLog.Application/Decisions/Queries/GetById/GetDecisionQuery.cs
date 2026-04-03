using DevLog.Domain.Interfaces;
using MediatR;

namespace DevLog.Application.Decisions.Queries.GetById;

public record GetDecisionQuery(Guid Id) : IRequest<DecisionResponse?>;

public class GetDecisionHandler(IDecisionRepository repo)
    : IRequestHandler<GetDecisionQuery, DecisionResponse?>
{
    public async Task<DecisionResponse?> Handle(GetDecisionQuery request, CancellationToken cancellationToken)
    {
        var decision = await repo.GetByIdAsync(request.Id, cancellationToken);
        return decision?.ToResponse();
    }
}
