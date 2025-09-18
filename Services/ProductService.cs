using System.Globalization; // For CultureInfo
using System.Linq.Expressions; // For Expression<Func<T, object>>
using System.Text; // For StringBuilder
using LUE.Web.DTOs;
using LUE.Web.Models;
using LUE.Web.Repositories; // Added for IProductRepository
using Microsoft.EntityFrameworkCore; // Needed for .ToListAsync() on IQueryable

namespace LUE.Web.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        /// <summary>
        /// Constructor for ProductService, injecting IProductRepository.
        /// </summary>
        /// <param name="productRepository">The repository for product data operations.</param>
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        /// <summary>
        /// Retrieves all products from the database, with optional sorting and filtering.
        /// </summary>
        /// <param name="sortBy">The field to sort by (e.g., "sku", "model", "price", "quantity", "enginetype").</param>
        /// <param name="sortOrder">The sort order ("asc" for ascending, "desc" for descending).</param>
        /// <param name="filterTypes">Optional: Filters products by a collection of ProductType enum values.</param>
        /// <returns>An asynchronous enumerable collection of Product entities.</returns>
        public async Task<IEnumerable<Product>> GetAllProductsAsync(
            string? sortBy,
            string? sortOrder,
            IEnumerable<ProductType>? filterTypes
        )
        {
            // Get an IQueryable from the repository. The query is NOT executed yet.
            IQueryable<Product> query = _productRepository.GetAllProducts();

            // Apply filtering if filterTypes are provided and contain any values.
            if (filterTypes != null && filterTypes.Any())
            {
                // Filter products where their Type is included in the provided filterTypes collection.
                query = query.Where(p => filterTypes.Contains(p.Type));
            }

            // Apply sorting based on sortBy and sortOrder parameters.
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                // Create a parameter expression for the Product type (e.g., 'p' in 'p.Model').
                var parameter = Expression.Parameter(typeof(Product), "p");
                // Create a property access expression using the sortBy string (e.g., 'p.Model').
                var property = Expression.Property(parameter, sortBy);
                // Create a lambda expression for sorting (e.g., 'p => p.Model').
                // Convert to object is necessary for generic OrderBy/OrderByDescending methods.
                var lambda = Expression.Lambda<Func<Product, object>>(
                    Expression.Convert(property, typeof(object)),
                    parameter
                );

                if (sortOrder?.ToLower() == "desc")
                {
                    query = query.OrderByDescending(lambda); // Apply descending order.
                }
                else
                {
                    query = query.OrderBy(lambda); // Apply ascending order (default).
                }
            }

            // Execute the query asynchronously and return the results as a list of Product entities.
            // This is where the database call is actually made.
            return await query.ToListAsync();
        }

        /// <summary>
        /// Retrieves a single product by its SKU asynchronously, delegating to the repository.
        /// </summary>
        /// <param name="sku">The SKU (Stock Keeping Unit) of the product to retrieve.</param>
        /// <returns>The Product entity if found, otherwise null.</returns>
        public async Task<Product?> GetProductBySkuAsync(string sku)
        {
            // Delegate the call to the product repository.
            return await _productRepository.GetProductBySkuAsync(sku);
        }

        /// <summary>
        /// Creates a new product in the database asynchronously, delegating to the repository.
        /// </summary>
        /// <param name="createProductDto">Data Transfer Object containing product details.</param>
        /// <returns>The newly created Product entity.</returns>
        /// <exception cref="InvalidOperationException">Thrown if a product with the same SKU already exists.</exception>
        public async Task<Product> CreateProductAsync(CreateProductDto createProductDto)
        {
            // Check if a product with the same SKU already exists using the repository.
            if (await _productRepository.ProductExistsAsync(createProductDto.SKU))
            {
                throw new InvalidOperationException(
                    $"Product with SKU '{createProductDto.SKU}' already exists."
                );
            }

            // Map the DTO to a Product entity.
            var product = new Product
            {
                SKU = createProductDto.SKU,
                Model = createProductDto.Model,
                HorsePower = createProductDto.HorsePower,
                Price = createProductDto.Price,
                Quantity = createProductDto.Quantity,
                DeliveryUnitQuantity = createProductDto.DeliveryUnitQuantity,
                SalesUnitQuantity = createProductDto.SalesUnitQuantity,
                Type = createProductDto.Type,
                MonthAndYearTimestamp = createProductDto.MonthAndYearTimestamp,
                EngineType = createProductDto.EngineType,
            };

            // Add the new product using the repository.
            await _productRepository.AddProductAsync(product);
            // Save changes to the database via the repository.
            await _productRepository.SaveChangesAsync();

            return product; // Return the newly created product entity.
        }

        /// <summary>
        /// Updates the quantity of an existing product asynchronously, delegating to the repository.
        /// This method now correctly implements the IProductService signature.
        /// </summary>
        /// <param name="sku">The SKU of the product to update.</param>
        /// <param name="quantityToAdd">The quantity to add to the existing product quantity.</param>
        /// <returns>True if the quantity was updated, false if the product was not found.</returns>
        public async Task<bool> UpdateProductQuantityAsync(string sku, int quantityToAdd)
        {
            var product = await _productRepository.GetProductBySkuAsync(sku);
            if (product == null)
            {
                return false; // Product not found.
            }

            product.Quantity += quantityToAdd; // Use quantityToAdd directly.

            // Update the product using the repository.
            await _productRepository.UpdateProductAsync(product);
            // Save changes to the database via the repository.
            await _productRepository.SaveChangesAsync();

            return true; // Quantity updated successfully.
        }

        /// <summary>
        /// Updates an existing product's details (excluding quantity) asynchronously, delegating to the repository.
        /// </summary>
        /// <param name="sku">The SKU of the product to update.</param>
        /// <param name="updateProductDto">Data Transfer Object with updated product details.</param>
        /// <returns>True if the product was updated, false if not found.</returns>
        public async Task<bool> UpdateProductAsync(string sku, UpdateProductDto updateProductDto)
        {
            // Find the existing product by SKU using the repository.
            var product = await _productRepository.GetProductBySkuAsync(sku);
            if (product == null)
            {
                return false; // Product not found.
            }

            // Update product properties from the DTO.
            product.Model = updateProductDto.Model;
            product.HorsePower = updateProductDto.HorsePower;
            product.Price = updateProductDto.Price;
            product.DeliveryUnitQuantity = updateProductDto.DeliveryUnitQuantity;
            product.SalesUnitQuantity = updateProductDto.SalesUnitQuantity;
            product.Type = updateProductDto.Type;
            product.EngineType = updateProductDto.EngineType;

            // Update the product using the repository.
            await _productRepository.UpdateProductAsync(product);
            // Save changes to the database via the repository.
            await _productRepository.SaveChangesAsync();

            return true; // Product updated successfully.
        }

        /// <summary>
        /// Deletes a product from the database asynchronously, delegating to the repository.
        /// </summary>
        /// <param name="sku">The SKU of the product to delete.</param>
        /// <returns>True if the product was deleted, false if not found.</returns>
        public async Task<bool> DeleteProductAsync(string sku)
        {
            var product = await _productRepository.GetProductBySkuAsync(sku);
            if (product == null)
            {
                return false; // Product not found.
            }

            // Delete the product using the repository.
            await _productRepository.DeleteProductAsync(sku);
            // Save changes to the database via the repository.
            await _productRepository.SaveChangesAsync();
            return true; // Product deleted successfully.
        }

        /// <summary>
        /// Exports product data to a CSV file.
        /// This method re-uses the GetAllProductsAsync logic to get filtered and sorted data,
        /// then formats it into a CSV string.
        /// </summary>
        /// <param name="sortBy">Field to sort by (e.g., "sku", "model", "price", "quantity", "enginetype").</param>
        /// <param name="sortOrder">Sort order ("asc" or "desc").</param>
        /// <param name="filterTypes">Filter by product type (e.g., "Sedan", "ConstructionEquipment").</param>
        /// <returns>A byte array representing the CSV content.</returns>
        public async Task<byte[]> ExportProductsToCsvAsync(
            string? sortBy,
            string? sortOrder,
            IEnumerable<ProductType>? filterTypes
        )
        {
            // Re-use the GetAllProductsAsync logic to get filtered and sorted data.
            // This method now internally uses the repository and returns Product entities.
            var products = await GetAllProductsAsync(sortBy, sortOrder, filterTypes);

            var csvContent = new StringBuilder();
            // Add CSV header.
            csvContent.AppendLine(
                "SKU,Model,HorsePower,Price,Quantity,DeliveryUnitQuantity,SalesUnitQuantity,Type,MonthAndYearTimestamp,EngineType"
            );

            // Iterate through Product entities and append their data to the CSV content.
            foreach (var product in products)
            {
                // Use InvariantCulture for consistent decimal formatting in CSV, especially for price,
                // to avoid issues with locale-specific decimal separators.
                csvContent.AppendLine(
                    $"{product.SKU},{product.Model},{product.HorsePower},{product.Price.ToString(CultureInfo.InvariantCulture)},{product.Quantity},{product.DeliveryUnitQuantity},{product.SalesUnitQuantity},{product.Type},{product.MonthAndYearTimestamp},{product.EngineType}"
                );
            }

            // Convert the StringBuilder content to a UTF-8 byte array.
            return Encoding.UTF8.GetBytes(csvContent.ToString());
        }
    }
}
