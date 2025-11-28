using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Products
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task UpdateAsync(int id, Product product);
        Task<bool> DeleteAsync(int id);

    }
}
