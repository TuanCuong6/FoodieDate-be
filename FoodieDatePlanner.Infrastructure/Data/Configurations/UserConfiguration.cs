using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        
        builder.Property(u => u.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
        builder.Property(u => u.Password).HasColumnName("password").HasMaxLength(255).IsRequired();
        builder.Property(u => u.CreatedAt).HasColumnName("create_at");
        
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
