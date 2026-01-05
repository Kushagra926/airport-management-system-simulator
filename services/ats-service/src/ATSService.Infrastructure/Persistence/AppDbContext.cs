using ATSService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ATSService.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<TaskAssignment> TaskAssignments => Set<TaskAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskAssignment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FlightNumber).IsRequired();
            entity.Property(e => e.TaskType).IsRequired();
            entity.Property(e => e.Priority).IsRequired();
        });
    }
}
