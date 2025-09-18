using LUE.Web.DTOs;
using LUE.Web.Models;

namespace LUE.Web.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync(
            PaymentStatus? paymentStatus = null,
            DeliveryStatus? deliveryStatus = null
        );
        Task<Order?> GetOrderByIdAsync(Guid id);
        Task<Order> PlaceOrderAsync(CreateOrderDto createOrderDto);
        Task<Order?> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusDto updateDto);
        Task<bool> DeleteOrderAsync(Guid id);
    }
}
