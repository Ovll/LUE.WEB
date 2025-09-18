using System.ComponentModel.DataAnnotations;
using LUE.Web.Models; // Reference to ProductType enum

namespace LUE.Web.DTOs
{
    // Data Transfer Objects  for returning product data to the client
    public class ProductDto
    {
        public string SKU { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int HorsePower { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int DeliveryUnitQuantity { get; set; }
        public int SalesUnitQuantity { get; set; }

        // Keep as enum type here; JsonStringEnumConverter in Program.cs will handle serialization to string.
        public ProductType Type { get; set; }
        public string MonthAndYearTimestamp { get; set; } = string.Empty; // Auto-generated

        // Keep as enum type here; JsonStringEnumConverter in Program.cs will handle serialization to string.
        public EngineType EngineType { get; set; }
    }

    // DTO for creating a new product (input from client)
    public class CreateProductDto
    {
        [Required(ErrorMessage = "SKU is required.")]
        [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters.")]
        public string SKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required.")]
        [StringLength(100, ErrorMessage = "Model cannot exceed 100 characters.")]
        public string Model { get; set; } = string.Empty; // Renamed from Name

        [Required(ErrorMessage = "HorsePower is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "HorsePower must be positive.")]
        public int HorsePower { get; set; } // New field

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Delivery Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Delivery Unit Quantity must be at least 1.")]
        public int DeliveryUnitQuantity { get; set; }

        [Required(ErrorMessage = "Sales Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Sales Unit Quantity must be at least 1.")]
        public int SalesUnitQuantity { get; set; }

        [Required(ErrorMessage = "Product Type is required.")]
        public ProductType Type { get; set; }

        [Required(ErrorMessage = "Engine Type is required.")]
        public EngineType EngineType { get; set; }

        [Required(ErrorMessage = "Month and Year Timestamp is required.")]
        public string MonthAndYearTimestamp { get; set; } = string.Empty; // Frontend should provide
    }

    // DTO for updating product quantity from production
    public class UpdateProductQuantityDto
    {
        [Required(ErrorMessage = "Quantity to add is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity to add must be positive.")]
        public int QuantityToAdd { get; set; }
    }

    // DTO for updating other product properties (input from client)
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "Model is required.")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "HorsePower is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "HorsePower must be a positive number.")]
        public int HorsePower { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be a positive number.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Delivery Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Delivery Unit Quantity must be a positive number.")]
        public int DeliveryUnitQuantity { get; set; }

        [Required(ErrorMessage = "Sales Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Sales Unit Quantity must be a positive number.")]
        public int SalesUnitQuantity { get; set; }

        [Required(ErrorMessage = "Product Type is required.")]
        public ProductType Type { get; set; }

        [Required(ErrorMessage = "Engine Type is required.")]
        public EngineType EngineType { get; set; }
    }
}
