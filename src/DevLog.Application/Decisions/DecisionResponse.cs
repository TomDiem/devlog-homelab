using DevLog.Domain.Enums;

namespace DevLog.Application.Decisions;

public record DecisionResponse(
    Guid Id,
    string Title,
    string Context,
    string Rationale,
    string Project,
    DecisionStatus Status,
    IReadOnlyCollection<string> Tags,
    Guid? SupersededById,
    IReadOnlyCollection<StatusChangeResponse> StatusHistory,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record StatusChangeResponse(
    DecisionStatus Status,
    string? Reason,
    DateTime OccurredAt);
