using DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.DTOs;
using System.Text;

namespace ProductApi.Endpoints;

public static class AppUsersEndpoints
{
    public static void MapAppUsersEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/auth/echo", () => "Hello from ProductApi – routing works! 🟢");


        app.MapPost("/api/auth/register", async (UserManager<AppUser> userManager, RegisterDto dto) =>
        {
            var user = new AppUser { UserName = dto.Email, Email = dto.Email };
            var result = await userManager.CreateAsync(user, dto.Password);
            return result.Succeeded ? Results.Ok() : Results.BadRequest(result.Errors);
        });

        //app.MapPost("/api/auth/login", async (LoginDto dto, UserManager<AppUser> um) =>
        //{
        //    var user = await um.FindByEmailAsync(dto.Email);
        //    if (user == null || !await um.CheckPasswordAsync(user, dto.Password))
        //        return Results.Unauthorized();

        //    var token = "";
        //    return Results.Ok(new { token });
        //});

        app.MapPost("/api/auth/login", async (AppDbContext db, UserManager <AppUser> userManager, LoginDto dto) =>
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
                return Results.Unauthorized();

            var key = Encoding.UTF8.GetBytes("your-super-secret-jwt-key-2025-change-in-production!!");
            var token = Services.Token.TokenServices.GenerateJwtToken(user, key);

            return Results.Ok(new { token });
        });
    }
}
