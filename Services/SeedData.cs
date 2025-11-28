using DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models;
using System.Reflection.Emit;

namespace Services;

public static class SeedData
{

    public static void Initialize(AppDbContext context)
    {
        if (!context.Products.Any()) // Check if data already exists
        {
            context.Products.AddRange(
                new Product { Id = 1, Name = "Laptop", Price = 999.99m, Category = "Electronics" },
                new Product { Id = 2, Name = "Mouse", Price = 25.50m, Category = "Electronics" },
                new Product { Id = 3, Name = "Coffee Mug", Price = 12.99m, Category = "Home" }
            );

            context.SaveChanges();
        }

        //if(!context.AppUsers.Any())
        //{
        //    var admin = new AppUser
        //    {
        //        UserName = "admin@example.com",
        //        Email = "admin@example.com",
        //        EmailConfirmed = true
        //    };

        //    PasswordHasher<AppUser> hasher = new();
        //    admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        //    context.AppUsers.Add(admin);

        //    context.SaveChanges();
        //}

    }
}