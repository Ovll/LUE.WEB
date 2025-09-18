using LUE.Web.DTOs;
using LUE.Web.Models;
using LUE.Web.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LUE.Web.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IClientRepository _clientRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IClientRepository clientRepository
        )
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _clientRepository = clientRepository;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync(
            PaymentStatus? paymentStatus = null,
            DeliveryStatus? deliveryStatus = null
        )
        {
            var orders = await _orderRepository.GetAllOrdersAsync();

            if (paymentStatus.HasValue)
            {
                orders = orders.Where(o => o.PaymentStatus == paymentStatus.Value);
            }
            if (deliveryStatus.HasValue)
            {
                orders = orders.Where(o => o.DeliveryStatus == deliveryStatus.Value);
            }

            return orders;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid id)
        {
            return await _orderRepository.GetOrderByIdAsync(id);
        }

        public async Task<Order> PlaceOrderAsync(CreateOrderDto createOrderDto)
        {
            var client = await _clientRepository.GetClientByIdAsync(createOrderDto.ClientId);
            if (client == null)
            {
                throw new InvalidOperationException(
                    $"Client with ID '{createOrderDto.ClientId}' not found."
                );
            }

            var order = new Order
            {
                ClientId = createOrderDto.ClientId,
                OrderDate = DateTime.UtcNow, // Use UTC for consistency
                PaymentStatus = PaymentStatus.Pending, // Default status
                DeliveryStatus = DeliveryStatus.InProcess, // Default status
                Items = new List<OrderItem>(),
            };

            decimal calculatedTotalPrice = 0;

            foreach (var itemDto in createOrderDto.Items)
            {
                var product = await _productRepository.GetProductBySkuAsync(itemDto.ProductSKU);
                if (product == null)
                {
                    throw new InvalidOperationException(
                        $"Product with SKU '{itemDto.ProductSKU}' not found."
                    );
                }
                if (product.Quantity < itemDto.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Not enough stock for product '{product.Model}' (SKU: {product.SKU}). Available: {product.Quantity}, Requested: {itemDto.Quantity}"
                    );
                }

                // Create OrderItem
                var orderItem = new OrderItem
                {
                    ProductSKU = itemDto.ProductSKU,
                    Quantity = itemDto.Quantity,
                    // Capture current price at time of order
                    UnitPrice = product.Price,
                };
                order.Items.Add(orderItem);

                // Update product inventory
                product.Quantity -= itemDto.Quantity;
                await _productRepository.UpdateProductAsync(product); // Mark product for update

                calculatedTotalPrice += orderItem.Quantity * orderItem.UnitPrice;
            }

            order.TotalPrice = calculatedTotalPrice;

            await _orderRepository.AddOrderAsync(order);
            await _productRepository.SaveChangesAsync(); // Save product changes
            await _orderRepository.SaveChangesAsync(); // Save order changes

            return order;
        }

        public async Task<Order?> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusDto updateDto)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);
            if (order == null)
                return null;

            if (updateDto.PaymentStatus.HasValue)
            {
                order.PaymentStatus = updateDto.PaymentStatus.Value;
            }
            if (updateDto.DeliveryStatus.HasValue)
            {
                order.DeliveryStatus = updateDto.DeliveryStatus.Value;
            }

            await _orderRepository.UpdateOrderAsync(order);
            await _orderRepository.SaveChangesAsync();

            return order;
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            var orderExists = await _orderRepository.OrderExistsAsync(id);
            if (!orderExists)
                return false;

            await _orderRepository.DeleteOrderAsync(id);
            await _orderRepository.SaveChangesAsync();
            return true;
        }
    }
}
