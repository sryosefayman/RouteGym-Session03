using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50).IsRequired();
        builder.Property(p => p.Description).HasColumnType("varchar").HasMaxLength(200).IsRequired();
        builder.Property(p => p.Price).HasColumnType("money");
        builder.Property(p => p.IsActive).HasDefaultValue(true);

        builder.ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));

        builder.HasData(
            new Plan { Id = 1, Name = "Basic", Description = "Access to gym floor and cardio area.", DurationDays = 30, Price = 500m, IsActive = true },
            new Plan { Id = 2, Name = "Premium", Description = "Gym floor, cardio, and group classes.", DurationDays = 90, Price = 1200m, IsActive = true },
            new Plan { Id = 3, Name = "Annual", Description = "Full access for a whole year.", DurationDays = 365, Price = 4000m, IsActive = true }
        );
    }
}
