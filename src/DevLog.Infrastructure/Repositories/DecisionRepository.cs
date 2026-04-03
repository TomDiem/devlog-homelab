using DevLog.Domain.Entities;
using DevLog.Domain.Enums;
using DevLog.Domain.Interfaces;
using DevLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DevLog.Infrastructure.Repositories;

public class DecisionRepository(DevLogDbContext context) : IDecisionRepository
{
    public async Task<Decision?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Decisions
            .Include(d => d.StatusHistory)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<Decision>> ListAsync(
        DecisionStatus? status = null,
        string? tag = null,
        string? project = null,
        CancellationToken ct = default)
    {
        var query = context.Decisions
            .Include(d => d.StatusHistory)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(project))
            query = query.Where(d => d.Project == project);

        var results = await query.ToListAsync(ct);

        // Tag filtering done in memory — JSON column querying in SQLite is unreliable with LINQ
        if (!string.IsNullOrWhiteSpace(tag))
            results = results.Where(d => d.Tags.Contains(tag.ToLowerInvariant().Trim())).ToList();

        return results;
    }

    public async Task AddAsync(Decision decision, CancellationToken ct = default)
    {
        await context.Decisions.AddAsync(decision, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Decision decision, CancellationToken ct = default)
    {
        await context.SaveChangesAsync(ct);
    }
}
