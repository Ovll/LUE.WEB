using System.Linq;
using LUE.Web.Models;

namespace LUE.Web.Repositories
{
    public interface IProductRepository
    {
        // This allows the service layer to build queries on top of it
        // before the query is executed against the database.
        IQueryable<Product> GetAllProducts();
        Task<Product?> GetProductBySkuAsync(string sku);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(string sku);
        Task<bool> ProductExistsAsync(string sku);
        Task SaveChangesAsync();
    }
}
