using DevLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevLog.Infrastructure.Persistence;

public class DevLogDbContext(DbContextOptions<DevLogDbContext> options) : DbContext(options)
{
    public DbSet<Decision> Decisions => Set<Decision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DevLogDbContext).Assembly);
    }
}
