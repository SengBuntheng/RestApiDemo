using RestApiDemo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestApiDemo.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync(int? categoryId = null, string? searchString = null);
        Task<Product?> GetProductByIdAsync(int id);
        Task CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<bool> ProductExistsAsync(int id);
    }
}
