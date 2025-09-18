using System.Net.Mime;
using LUE.Web.DTOs;
using LUE.Web.Models;
using LUE.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LUE.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Gets all products, with optional sorting and filtering.
        /// </summary>
        /// <param name="sortBy">Field to sort by (e.g., "sku", "model", "price", "quantity", "enginetype").</param>
        /// <param name="sortOrder">Sort order ("asc" or "desc").</param>
        /// <param name="filterTypes">Optional: Filters products by a list of ProductType enum values.</param>
        /// <returns>A list of products.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] string? sortBy,
            [FromQuery] string? sortOrder,
            // Changed from ProductType? to IEnumerable<ProductType>? to allow multiple filter values
            [FromQuery]
                IEnumerable<ProductType>? filterTypes
        )
        {
            var products = await _productService.GetAllProductsAsync(
                sortBy,
                sortOrder,
                filterTypes
            );
            // Map the Product entities to ProductDto for the API response.
            var productDtos = products.Select(p => new ProductDto
            {
                SKU = p.SKU,
                Model = p.Model,
                HorsePower = p.HorsePower,
                Price = p.Price,
                Quantity = p.Quantity,
                DeliveryUnitQuantity = p.DeliveryUnitQuantity,
                SalesUnitQuantity = p.SalesUnitQuantity,
                Type = p.Type,
                MonthAndYearTimestamp = p.MonthAndYearTimestamp,
                EngineType = p.EngineType,
            });
            return Ok(productDtos); // 200 OK with the list of products
        }

        /// <summary>
        /// Gets a product by its SKU.
        /// </summary>
        /// <param name="sku">The SKU of the product to retrieve.</param>
        /// <returns>The product data.</returns>
        [HttpGet("{sku}")] // This attribute indicates that this method handles HTTP GET requests with a SKU parameter in the route.
        [ProducesResponseType(StatusCodes.Status200OK)] // Documents the expected successful response status code
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Documents the expected not found response status code
        public async Task<ActionResult<ProductDto>> GetProductBySku(string sku)
        {
            var product = await _productService.GetProductBySkuAsync(sku);
            if (product == null)
            {
                // If no product is found with the given SKU, return a 404 Not Found response.
                return NotFound($"Product with SKU '{sku}' not found.");
            }
            // Map the Product entity to ProductDto before returning.
            var productDto = new ProductDto
            {
                SKU = product.SKU,
                Model = product.Model,
                HorsePower = product.HorsePower,
                Price = product.Price,
                Quantity = product.Quantity,
                DeliveryUnitQuantity = product.DeliveryUnitQuantity,
                SalesUnitQuantity = product.SalesUnitQuantity,
                Type = product.Type,
                MonthAndYearTimestamp = product.MonthAndYearTimestamp,
                EngineType = product.EngineType,
            };
            return Ok(productDto); // 200 OK with the product data
        }

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="createProductDto">The product data to create.</param>
        /// <returns>The created product data.</returns>
        [HttpPost] // This attribute indicates that this method handles HTTP POST requests.
        [ProducesResponseType(StatusCodes.Status201Created)] // Documents the expected created response status code
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Documents the expected bad request status code
        public async Task<ActionResult<ProductDto>> CreateProduct(
            [FromBody] CreateProductDto createProductDto
        )
        {
            // Validate the incoming DTO based on its data annotations.
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return 400 Bad Request with validation errors.
            }

            try
            {
                // Call the service to add the product to the database.
                var newProduct = await _productService.CreateProductAsync(createProductDto);
                var newProductDto = new ProductDto
                {
                    SKU = newProduct.SKU,
                    Model = newProduct.Model,
                    HorsePower = newProduct.HorsePower,
                    Price = newProduct.Price,
                    Quantity = newProduct.Quantity,
                    DeliveryUnitQuantity = newProduct.DeliveryUnitQuantity,
                    SalesUnitQuantity = newProduct.SalesUnitQuantity,
                    Type = newProduct.Type,
                    MonthAndYearTimestamp = newProduct.MonthAndYearTimestamp,
                    EngineType = newProduct.EngineType,
                };
                // Return a 201 Created response with the newly created product's data
                // and a 'Location' header pointing to the new resource's URI.
                return CreatedAtAction(
                    nameof(GetProductBySku),
                    new { sku = newProduct.SKU },
                    newProductDto
                );
            }
            catch (InvalidOperationException ex)
            {
                // Catch specific exceptions, e.g., if SKU already exists.
                return BadRequest(ex.Message); // Return 400 Bad Request with the error message.
            }
        }

        /// <summary>
        /// Updates an existing product's details (excluding quantity).
        /// </summary>
        /// <param name="sku">The SKU of the product to update.</param>
        /// <param name="updateProductDto">The updated product data.</param>
        /// <returns>No content if successful.</returns>
        [HttpPut("{sku}")] // Handles HTTP PUT requests with a SKU parameter.
        [ProducesResponseType(StatusCodes.Status204NoContent)] // Documents 204 No Content response
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Documents 400 Bad Request response
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Documents 404 Not Found response
        public async Task<ActionResult> UpdateProduct(
            string sku,
            [FromBody] UpdateProductDto updateProductDto
        )
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return 400 Bad Request if validation fails.
            }

            var updated = await _productService.UpdateProductAsync(sku, updateProductDto);
            if (!updated)
            {
                return NotFound($"Product with SKU '{sku}' not found."); // Return 404 if product not found.
            }
            return NoContent(); // 204 No Content on successful update.
        }

        /// <summary>
        /// Updates the quantity of an existing product.
        /// </summary>
        /// <param name="sku">The SKU of the product to update.</param>
        /// <param name="updateQuantityDto">The quantity update data.</param>
        /// <returns>No content if successful.</returns>
        [HttpPatch("{sku}/quantity")] // Handles HTTP PATCH requests for quantity updates.
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateProductQuantity(
            string sku,
            [FromBody] UpdateProductQuantityDto updateQuantityDto
        )
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _productService.UpdateProductQuantityAsync(
                sku,
                updateQuantityDto.QuantityToAdd
            );
            if (!updated)
            {
                return NotFound($"Product with SKU '{sku}' not found.");
            }
            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Deletes a product by its SKU.
        /// </summary>
        /// <param name="sku">The SKU of the product to delete.</param>
        /// <returns>No content if successful.</returns>
        [HttpDelete("{sku}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteProduct(string sku)
        {
            var deleted = await _productService.DeleteProductAsync(sku);
            if (!deleted)
            {
                return NotFound($"Product with SKU '{sku}' not found.");
            }
            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Exports product data to a CSV file.
        /// </summary>
        /// <param name="sortBy">Field to sort by (e.g., "sku", "model", "price", "quantity", "enginetype").</param>
        /// <param name="sortOrder">Sort order ("asc" or "desc").</param>
        /// <param name="filterTypes">Filter by product type (e.g., "Sedan", "ConstructionEquipment").</param>
        /// <returns>A CSV file.</returns>
        [HttpGet("export-csv")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileContentResult> ExportProductsCsv(
            [FromQuery] string? sortBy,
            [FromQuery] string? sortOrder,
            // Changed from ProductType? to IEnumerable<ProductType>? for export as well
            [FromQuery]
                IEnumerable<ProductType>? filterTypes
        )
        {
            var csvBytes = await _productService.ExportProductsToCsvAsync(
                sortBy,
                sortOrder,
                filterTypes
            );
            return File(csvBytes, MediaTypeNames.Text.Csv, "products.csv");
        }

        /// <summary>
        /// Gets all available product type names from the ProductType enum.
        /// </summary>
        /// <returns>A list of product type names.</returns>
        [HttpGet("~/api/ProductTypes")] // Custom route to avoid conflict with ProductsController's base route
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<string>> GetProductTypeNames()
        {
            // Use Enum.GetNames to get string names of enum values.
            var typeNames = Enum.GetNames(typeof(ProductType));
            return Ok(typeNames);
        }

        /// <summary>
        /// Gets all available engine type names from the EngineType enum.
        /// </summary>
        /// <returns>A list of engine type names.</returns>
        [HttpGet("~/api/EngineTypes")] // Custom route to avoid conflict
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<string>> GetEngineTypeNames()
        {
            var typeNames = Enum.GetNames(typeof(EngineType));
            return Ok(typeNames);
        }
    }
}
