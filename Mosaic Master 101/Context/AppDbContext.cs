using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Mosaic_Master_101.Models;

namespace Mosaic_Master_101.Context;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions options):base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Position>Positions  { get; set; }
}
