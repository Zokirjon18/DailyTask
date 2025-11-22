using Microsoft.EntityFrameworkCore;
using DailyTask.Domain.Entities;

namespace DailyTask.DAL.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<MyTask> DailyTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MyTask>().Property(t => t.Description).IsRequired(false);
    }
}
