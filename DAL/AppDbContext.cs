namespace DAL;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models;

public class AppDbContext: IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Seed some data
        //modelBuilder.Entity<Product>().HasData(
        //    new Product { Id = 1, Name = "Laptop", Price = 999.99m, Category = "Electronics" },
        //    new Product { Id = 2, Name = "Mouse", Price = 25.50m, Category = "Electronics" },
        //    new Product { Id = 3, Name = "Coffee Mug", Price = 12.99m, Category = "Home" }
        //);

        // Seed admin user
        //var admin = new AppUser
        //{
        //    UserName = "admin@example.com",
        //    Email = "admin@example.com",
        //    EmailConfirmed = true
        //};
        //PasswordHasher<AppUser> hasher = new();
        //admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        //modelBuilder.Entity<AppUser>().HasData(admin);
    }

}
