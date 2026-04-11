using System;
using System.Collections.Generic;
using FoodieDatePlanner.Infrastructure.Entities.Generated;
using Microsoft.EntityFrameworkCore;

namespace FoodieDatePlanner.Infrastructure.Data;

public partial class FoodieDateContext : DbContext
{
    public FoodieDateContext(DbContextOptions<FoodieDateContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Couple> Couples { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Couple>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
