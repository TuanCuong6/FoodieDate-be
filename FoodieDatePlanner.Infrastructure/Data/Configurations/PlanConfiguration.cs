using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Infrastructure.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CoupleId)
            .IsRequired();

        builder.Property(p => p.RestaurantId)
            .IsRequired();

        builder.Property(p => p.CreatedBy)
            .IsRequired()
            .HasColumnName("CreatedBy"); // Explicitly map to avoid shadow property

        builder.Property(p => p.PlanDate)
            .IsRequired();

        builder.Property(p => p.PlanTime)
            .IsRequired(false);

        builder.Property(p => p.Notes)
            .HasMaxLength(500);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<int>();
    }
}
