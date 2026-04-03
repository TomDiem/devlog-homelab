using DevLog.Domain.Enums;

namespace DevLog.Domain.Entities;

public class StatusChange
{
    private StatusChange() { } // EF Core

    public StatusChange(DecisionStatus status, string? reason)
    {
        Id = Guid.NewGuid();
        Status = status;
        Reason = reason;
        OccurredAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public DecisionStatus Status { get; private set; }
    public string? Reason { get; private set; }
    public DateTime OccurredAt { get; private set; }
}