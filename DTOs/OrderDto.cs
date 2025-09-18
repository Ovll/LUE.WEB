using System.ComponentModel.DataAnnotations;
using LUE.Web.Models;

namespace LUE.Web.DTOs
{
    public class OrderItemDto
    {
        [Required]
        public string ProductSKU { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ProductName { get; set; } = string.Empty;
    }

    public class CreateOrderDto
    {
        [Required]
        public Guid ClientId { get; set; }

        [Required]
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; }
        public decimal TotalPrice { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class UpdateOrderStatusDto
    {
        public PaymentStatus? PaymentStatus { get; set; }
        public DeliveryStatus? DeliveryStatus { get; set; }
    }
}
