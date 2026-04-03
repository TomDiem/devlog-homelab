using DevLog.Domain.Entities;
using DevLog.Domain.Enums;

namespace DevLog.Domain.Interfaces;

public interface IDecisionRepository
{
    Task<Decision?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Decision>> ListAsync(
        DecisionStatus? status = null,
        string? tag = null,
        string? project = null,
        CancellationToken ct = default);
    Task AddAsync(Decision decision, CancellationToken ct = default);
    Task UpdateAsync(Decision decision, CancellationToken ct = default);
}