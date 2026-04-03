using DevLog.Domain.Interfaces;
using DevLog.Infrastructure.Persistence;
using DevLog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevLog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=devlog.db";

        services.AddDbContext<DevLogDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IDecisionRepository, DecisionRepository>();

        return services;
    }

    public static void InitializeDatabase(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DevLogDbContext>();
        db.Database.EnsureCreated();
    }
}
