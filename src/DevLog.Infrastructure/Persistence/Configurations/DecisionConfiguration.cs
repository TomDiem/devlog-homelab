using System.Text.Json;
using DevLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLog.Infrastructure.Persistence.Configurations;

public class DecisionConfiguration : IEntityTypeConfiguration<Decision>
{
    public void Configure(EntityTypeBuilder<Decision> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Title).IsRequired().HasMaxLength(200);
        builder.Property(d => d.Context).IsRequired().HasMaxLength(2000);
        builder.Property(d => d.Rationale).IsRequired().HasMaxLength(2000);
        builder.Property(d => d.Project).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Status).HasConversion<string>();

        // Tags: IReadOnlyCollection<string> — EF 8+ auto-discovers it as a primitive collection.
        // Ignore the property and map the backing field directly to avoid double-mapping.
        builder.Ignore(d => d.Tags);

        var tagsComparer = new ValueComparer<List<string>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        builder.Property<List<string>>("_tags")
            .HasColumnName("Tags")
            .HasConversion(
                tags => JsonSerializer.Serialize(tags, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<string>>(json, (JsonSerializerOptions?)null) ?? new List<string>())
            .Metadata.SetValueComparer(tagsComparer);

        // StatusHistory: use ToJson() so EF Core stores the entire array as a JSON column.
        // This avoids DbUpdateConcurrencyException when new StatusChange items are added via the
        // backing field — EF Core treats the whole JSON column as one value and re-serializes it,
        // rather than trying to INSERT/UPDATE individual rows in a split table.
        builder.OwnsMany(d => d.StatusHistory, sh =>
        {
            sh.ToJson();
            sh.Property(s => s.Id);
            sh.Property(s => s.Status).HasConversion<string>();
            sh.Property(s => s.Reason);
            sh.Property(s => s.OccurredAt);
        });

        builder.Navigation(d => d.StatusHistory)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
