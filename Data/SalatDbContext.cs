using Microsoft.EntityFrameworkCore;
using Salat.Models;

namespace Salat.Data;

public class SalatDbContext : DbContext
{
    public SalatDbContext(DbContextOptions<SalatDbContext> options) : base(options) { }

    public DbSet<FoodItem> FoodItems => Set<FoodItem>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<FoodComponent> FoodComponents => Set<FoodComponent>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<FoodItem>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Food>().HasIndex(x => x.Name).IsUnique();

        b.Entity<FoodComponent>()
            .HasOne(c => c.Food)
            .WithMany(f => f.Components)
            .HasForeignKey(c => c.FoodId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<FoodComponent>()
            .HasOne(c => c.FoodItem)
            .WithMany()
            .HasForeignKey(c => c.FoodItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
