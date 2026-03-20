using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Infrastructure.Data.Configurations;

public class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("areas");
        
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        
        builder.Property(a => a.CoupleId).HasColumnName("couple_id").IsRequired();
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(a => a.CreatedAt).HasColumnName("created_at");
        
        // Unique constraint
        builder.HasIndex(a => new { a.CoupleId, a.Name }).IsUnique();
        
        // Relationships
        builder.HasOne(a => a.Couple)
            .WithMany(c => c.Areas)
            .HasForeignKey(a => a.CoupleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
