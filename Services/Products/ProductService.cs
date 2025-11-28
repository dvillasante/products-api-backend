using DAL;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services.Products;

public class ProductService : IProductService
{
   private readonly AppDbContext _dbContext;

    //public ProductService(AppDbContext db) => _dbContext = db; MODERN CONSTRUCTOR

    public ProductService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbContext.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbContext.Products.FindAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        return product;
    }
    public async Task UpdateAsync(int id, Product product)
    {
        product.Id = id; // ensure ID matches route
        _dbContext.Entry(product).State = EntityState.Modified;

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _dbContext.Products.FindAsync(id);
        if (product is null) return false;

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();

        return true;
    }
}
