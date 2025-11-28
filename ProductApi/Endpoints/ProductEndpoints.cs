using DAL;
using Models;
using Services.Products;

namespace ProductApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        //app.MapGet("/api/products", async (AppDbContext db) =>
        //    await db.Products.ToListAsync());

        app.MapGet("/api/products", async (IProductService service) =>
            await service.GetAllAsync());

        //app.MapGet("/api/products/{id:int}", async (int id, AppDbContext db) =>
        //    await db.Products.FindAsync(id) is Product product
        //        ? Results.Ok(product)
        //        : Results.NotFound());

        app.MapGet("/api/products/{id:int}", async (int id, IProductService service) =>
             await service.GetByIdAsync(id) is Product product ? Results.Ok(product) : Results.NotFound());

        //app.MapPost("/api/products", async (Product product, AppDbContext db) =>
        //{
        //    db.Products.Add(product);
        //    await db.SaveChangesAsync();
        //    return Results.Created($"/api/products/{product.Id}", product);
        //});

        app.MapPost("/api/products", async (Product product, IProductService service) =>
        {
            var result = await service.CreateAsync(product);
            return Results.Created($"/api/products/{product.Id}", result);
        });

        //app.MapPut("/api/products/{id:int}", async (int id, Product updatedProduct, AppDbContext db) =>
        //{
        //    var product = await db.Products.FindAsync(id);
        //    if (product is null) return Results.NotFound();

        //    product.Name = updatedProduct.Name;
        //    product.Price = updatedProduct.Price;
        //    product.Category = updatedProduct.Category;

        //    await db.SaveChangesAsync();
        //    return Results.NoContent();
        //});

        app.MapPut("/api/products/{id:int}", async (int id, Product updatedProduct, IProductService service) =>
        {
            await service.UpdateAsync(id, updatedProduct);
            return Results.NoContent();
        });

        //app.MapDelete("/api/products/{id:int}", async (int id, AppDbContext db) =>
        //{
        //    if (await db.Products.FindAsync(id) is Product product)
        //    {
        //        db.Products.Remove(product);
        //        await db.SaveChangesAsync();
        //        return Results.NoContent();
        //    }
        //    return Results.NotFound();
        //});

        app.MapDelete("/api/products/{id:int}", async (int id, IProductService service) =>
        {
                return await service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
        });
    }
}
