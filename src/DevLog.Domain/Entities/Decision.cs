using DevLog.Domain.Common;
using DevLog.Domain.Enums;

namespace DevLog.Domain.Entities;

public class Decision : AuditableEntity
{
    private List<string> _tags = [];
    private readonly List<StatusChange> _statusHistory = [];

    private Decision(){}

    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Context { get; private set; } = null!;
    public string Rationale { get; private set; } = null!;
    public string Project { get; private set; } = null!;
    public DecisionStatus Status { get; private set; }
    public Guid? SupersededById { get; private set; }
    public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<StatusChange> StatusHistory => _statusHistory.AsReadOnly();

    public static Decision Create(string title, string context, string rationale, string project, IEnumerable<string> tags)
    {
        var decision = new Decision
        {
            Id = Guid.NewGuid(),
            Title = title,
            Context = context,
            Rationale = rationale,
            Project = project,
            Status = DecisionStatus.Proposed,
            CreatedAt = DateTime.UtcNow
        };

        if(tags is not null)
            decision._tags.AddRange(tags.Select(t => t.ToLowerInvariant().Trim()));
        
        decision._statusHistory.Add(new StatusChange(DecisionStatus.Proposed, "Decision created"));
        return decision;
    }

      public Result TransitionTo(DecisionStatus newStatus, string? reason = null)
    {
        var validationResult = ValidateTransition(newStatus);
        if (validationResult.IsFailure)
            return validationResult;

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        _statusHistory.Add(new StatusChange(newStatus, reason));

        return Result.Success();
    }

    public void MarkSupersededBy(Guid newDecisionId)
    {
        SupersededById = newDecisionId;
        TransitionTo(DecisionStatus.Superseded, $"Superseded by {newDecisionId}");
    }

    private Result ValidateTransition(DecisionStatus newStatus)
    {
        var allowed = GetAllowedTransitions();

        return allowed.Contains(newStatus)
            ? Result.Success()
            : Result.Failure(
                $"Cannot transition from '{Status}' to '{newStatus}'. " +
                $"Allowed: {string.Join(", ", allowed)}.");
    }

    private HashSet<DecisionStatus> GetAllowedTransitions() => Status switch
    {
        DecisionStatus.Proposed => [DecisionStatus.Accepted],
        DecisionStatus.Accepted => [DecisionStatus.Deprecated, DecisionStatus.Superseded],
        DecisionStatus.Deprecated => [],
        DecisionStatus.Superseded => [],
        _ => []
    };
}