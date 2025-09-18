using System.Linq;
using LUE.Web.Data;
using LUE.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LUE.Web.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns an IQueryable of all products.
        /// The query is NOT executed here; it allows for further filtering and sorting
        /// to be applied in the service layer before the database call is made.
        /// </summary>
        /// <returns>An IQueryable that can be used to build database queries.</returns>
        public IQueryable<Product> GetAllProducts()
        {
            // Return the DbSet directly as an IQueryable.
            // The actual database query will be executed later when ToListAsync() or similar is called.
            return _context.Products;
        }

        public async Task<Product?> GetProductBySkuAsync(string sku)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            return Task.CompletedTask;
        }

        public async Task DeleteProductAsync(string sku)
        {
            var product = await GetProductBySkuAsync(sku);
            if (product != null)
            {
                _context.Products.Remove(product);
            }
        }

        public async Task<bool> ProductExistsAsync(string sku)
        {
            return await _context.Products.AnyAsync(p => p.SKU == sku);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
