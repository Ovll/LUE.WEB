using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LUE.Web.Models
{
    public enum ProductType
    {
        ConstructionEquipment,
        Sedan,
        SUV,
        Hatchback,
        ElectricVehicle,
    }

    public enum EngineType
    {
        Diesel,
        Gasoline,
        Electric,
    }

    public class Product
    {
        [Key] // Defines SKU as the primary key
        public string SKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required.")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "HorsePower is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "HorsePower must be a positive number.")]
        public int HorsePower { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be a positive number.")] // Use decimal.MaxValue for range
        [Column(TypeName = "decimal(18,2)")] // Explicitly define database column type for precision
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Delivery Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Delivery Unit Quantity must be a positive number.")]
        public int DeliveryUnitQuantity { get; set; }

        [Required(ErrorMessage = "Sales Unit Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Sales Unit Quantity must be a positive number.")]
        public int SalesUnitQuantity { get; set; }

        [Required(ErrorMessage = "Product Type is required.")]
        public ProductType Type { get; set; } // Enum type

        [Required(ErrorMessage = "Month and Year Timestamp is required.")]
        public string MonthAndYearTimestamp { get; set; } = string.Empty; // e.g., "07/2025"

        [Required(ErrorMessage = "Engine Type is required.")]
        public EngineType EngineType { get; set; } // Enum type
    }
}
