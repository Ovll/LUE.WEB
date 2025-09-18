using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LUE.Web.Models
{
    public class OrderItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid(); // Primary key for OrderItem
        public Guid OrderId { get; set; } // Foreign key to Order
        public Order Order { get; set; } = null!; // Navigation property

        public string ProductSKU { get; set; } = string.Empty; // Foreign key to Product
        public Product Product { get; set; } = null!; // Navigation property

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; } // Price at the time of order
    }
}
