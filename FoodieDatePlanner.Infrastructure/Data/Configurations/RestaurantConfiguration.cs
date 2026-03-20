using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Infrastructure.Data.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("restaurants");
        
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");
        
        builder.Property(r => r.CoupleId).HasColumnName("couple_id").IsRequired();
        builder.Property(r => r.AreaId).HasColumnName("area_id").IsRequired();
        builder.Property(r => r.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(r => r.Address).HasColumnName("address");
        builder.Property(r => r.Phone).HasColumnName("phone").HasMaxLength(20);
        builder.Property(r => r.Source).HasColumnName("source").HasMaxLength(50);
        builder.Property(r => r.SourceUrl).HasColumnName("source_url");
        builder.Property(r => r.Notes).HasColumnName("notes");
        builder.Property(r => r.Status).HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(r => r.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        builder.Property(r => r.LastVisitDate).HasColumnName("last_visit_date");
        
        // Relationships
        builder.HasOne(r => r.Couple)
            .WithMany(c => c.Restaurants)
            .HasForeignKey(r => r.CoupleId);
            
        builder.HasOne(r => r.Area)
            .WithMany(a => a.Restaurants)
            .HasForeignKey(r => r.AreaId);
            
        builder.HasOne(r => r.Creator)
            .WithMany(u => u.CreatedRestaurants)
            .HasForeignKey(r => r.CreatedBy);
    }
}
