using LUE.Web.DTOs;
using LUE.Web.Models; // Assuming Product model and ProductType/EngineType enums are here

namespace LUE.Web.Services
{
    public interface IProductService
    {
        // Changed from string? filterTypesJson to IEnumerable<ProductType>? filterTypes
        Task<IEnumerable<Product>> GetAllProductsAsync(
            string? sortBy,
            string? sortOrder,
            IEnumerable<ProductType>? filterTypes
        );

        // Returns the Product model for internal service use, DTO conversion happens in controller
        Task<Product?> GetProductBySkuAsync(string sku);

        // Uses specific DTOs for creation, quantity update, and general update
        Task<Product> CreateProductAsync(CreateProductDto productDto);
        Task<bool> UpdateProductQuantityAsync(string sku, int quantityToAdd);
        Task<bool> UpdateProductAsync(string sku, UpdateProductDto productDto);

        Task<bool> DeleteProductAsync(string sku);

        // Changed from string? filterTypesJson to IEnumerable<ProductType>? filterTypes
        Task<byte[]> ExportProductsToCsvAsync(
            string? sortBy,
            string? sortOrder,
            IEnumerable<ProductType>? filterTypes
        );
    }
}
