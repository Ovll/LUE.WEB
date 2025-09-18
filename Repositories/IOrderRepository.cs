using LUE.Web.Models;

namespace LUE.Web.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(Guid id);
        Task AddOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(Guid id);
        Task<bool> OrderExistsAsync(Guid id);
        Task SaveChangesAsync();
    }
}
