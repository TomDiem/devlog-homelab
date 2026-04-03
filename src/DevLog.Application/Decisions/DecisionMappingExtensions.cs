using DevLog.Domain.Entities;

namespace DevLog.Application.Decisions;

public static class DecisionMappingExtensions
{
    public static DecisionResponse ToResponse(this Decision d) => new(
        d.Id,
        d.Title,
        d.Context,
        d.Rationale,
        d.Project,
        d.Status,
        d.Tags,
        d.SupersededById,
        d.StatusHistory
            .Select(s => new StatusChangeResponse(s.Status, s.Reason, s.OccurredAt))
            .ToList(),
        d.CreatedAt,
        d.UpdatedAt);
}
