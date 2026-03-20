using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Infrastructure.Data.Configurations;

public class CoupleConfiguration : IEntityTypeConfiguration<Couple>
{
    public void Configure(EntityTypeBuilder<Couple> builder)
    {
        builder.ToTable("couples");
        
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        
        builder.Property(c => c.User1Id).HasColumnName("user1_id").IsRequired();
        builder.Property(c => c.User2Id).HasColumnName("user2_id").IsRequired();
        builder.Property(c => c.CoupleName).HasColumnName("couple_name").HasMaxLength(100);
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        
        // Relationships
        builder.HasOne(c => c.User1)
            .WithMany(u => u.CouplesAsUser1)
            .HasForeignKey(c => c.User1Id)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(c => c.User2)
            .WithMany(u => u.CouplesAsUser2)
            .HasForeignKey(c => c.User2Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
