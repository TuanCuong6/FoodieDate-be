using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Infrastructure.Data;

/// <summary>
/// DbContext cho ứng dụng
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Couple> Couples { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<VisitHistory> VisitHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
