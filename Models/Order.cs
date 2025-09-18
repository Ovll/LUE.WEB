using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LUE.Web.Models
{
    public enum PaymentStatus
    {
        Pending,
        Paid,
    }

    public enum DeliveryStatus
    {
        InProcess,
        Fulfilled,
    }

    public class Order
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid(); // Order Number (unique ID)
        public Guid ClientId { get; set; } // Foreign key to Client
        public Client Client { get; set; } = null!; // Navigation property

        public DateTime OrderDate { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; } // Calculated based on order items

        // Navigation property for order items
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
