using LUE.Web.DTOs;
using LUE.Web.Models;
using LUE.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LUE.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Gets all orders, with optional filtering by payment and delivery status.
        /// </summary>
        /// <param name="paymentStatus">Filter by payment status (Pending, Paid).</param>
        /// <param name="deliveryStatus">Filter by delivery status (InProcess, Fulfilled).</param>
        /// <returns>A list of orders.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders(
            [FromQuery] PaymentStatus? paymentStatus,
            [FromQuery] DeliveryStatus? deliveryStatus
        )
        {
            var orders = await _orderService.GetAllOrdersAsync(paymentStatus, deliveryStatus);
            return Ok(
                orders.Select(o => new OrderDto
                {
                    Id = o.Id,
                    ClientId = o.ClientId,
                    ClientName = o.Client?.Name ?? "Unknown Client",
                    OrderDate = o.OrderDate,
                    PaymentStatus = o.PaymentStatus,
                    DeliveryStatus = o.DeliveryStatus,
                    TotalPrice = o.TotalPrice,
                    Items = o
                        .Items.Select(oi => new OrderItemDto
                        {
                            ProductSKU = oi.ProductSKU,
                            Quantity = oi.Quantity,
                            UnitPrice = oi.UnitPrice,
                            ProductName = oi.Product?.Model ?? "Unknown Product",
                        })
                        .ToList(),
                })
            );
        }

        /// <summary>
        /// Gets an order by its ID.
        /// </summary>
        /// <param name="id">The order's ID (Order Number).</param>
        /// <returns>The order details.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound($"Order with ID '{id}' not found.");
            }

            return Ok(
                new OrderDto
                {
                    Id = order.Id,
                    ClientId = order.ClientId,
                    ClientName = order.Client?.Name ?? "Unknown Client",
                    OrderDate = order.OrderDate,
                    PaymentStatus = order.PaymentStatus,
                    DeliveryStatus = order.DeliveryStatus,
                    TotalPrice = order.TotalPrice,
                    Items = order
                        .Items.Select(oi => new OrderItemDto
                        {
                            ProductSKU = oi.ProductSKU,
                            Quantity = oi.Quantity,
                            UnitPrice = oi.UnitPrice,
                            ProductName = oi.Product?.Model ?? "Unknown Product",
                        })
                        .ToList(),
                }
            );
        }

        /// <summary>
        /// Places a new order. This will also update product inventory.
        /// </summary>
        /// <param name="createOrderDto">Order creation data including client ID and items.</param>
        /// <returns>The created order.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OrderDto>> PlaceOrder(
            [FromBody] CreateOrderDto createOrderDto
        )
        {
            try
            {
                var createdOrder = await _orderService.PlaceOrderAsync(createOrderDto);
                return CreatedAtAction(
                    nameof(GetOrder),
                    new { id = createdOrder.Id },
                    new OrderDto
                    {
                        Id = createdOrder.Id,
                        ClientId = createdOrder.ClientId,
                        ClientName = createdOrder.Client?.Name ?? "Unknown Client",
                        OrderDate = createdOrder.OrderDate,
                        PaymentStatus = createdOrder.PaymentStatus,
                        DeliveryStatus = createdOrder.DeliveryStatus,
                        TotalPrice = createdOrder.TotalPrice,
                        Items = createdOrder
                            .Items.Select(oi => new OrderItemDto
                            {
                                ProductSKU = oi.ProductSKU,
                                Quantity = oi.Quantity,
                                UnitPrice = oi.UnitPrice,
                                ProductName = oi.Product?.Model ?? "Unknown Product",
                            })
                            .ToList(),
                    }
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // e.g., Client not found, insufficient stock, product not found
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // Validation error
            }
        }

        /// <summary>
        /// Updates the payment or delivery status of an order.
        /// </summary>
        /// <param name="id">The order's ID.</param>
        /// <param name="updateDto">New payment status or delivery status.</param>
        /// <returns>The updated order.</returns>
        [HttpPut("{id}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OrderDto>> UpdateOrderStatus(
            Guid id,
            [FromBody] UpdateOrderStatusDto updateDto
        )
        {
            try
            {
                var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, updateDto);
                if (updatedOrder == null)
                {
                    return NotFound($"Order with ID '{id}' not found.");
                }
                return Ok(
                    new OrderDto
                    {
                        Id = updatedOrder.Id,
                        ClientId = updatedOrder.ClientId,
                        ClientName = updatedOrder.Client?.Name ?? "Unknown Client",
                        OrderDate = updatedOrder.OrderDate,
                        PaymentStatus = updatedOrder.PaymentStatus,
                        DeliveryStatus = updatedOrder.DeliveryStatus,
                        TotalPrice = updatedOrder.TotalPrice,
                        Items = updatedOrder
                            .Items.Select(oi => new OrderItemDto
                            {
                                ProductSKU = oi.ProductSKU,
                                Quantity = oi.Quantity,
                                UnitPrice = oi.UnitPrice,
                                ProductName = oi.Product?.Model ?? "Unknown Product",
                            })
                            .ToList(),
                    }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // Validation error
            }
        }

        /// <summary>
        /// Deletes an order by ID.
        /// </summary>
        /// <param name="id">The order's ID to delete.</param>
        /// <returns>No content if successful.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteOrder(Guid id)
        {
            var deleted = await _orderService.DeleteOrderAsync(id);
            if (!deleted)
            {
                return NotFound($"Order with ID '{id}' not found.");
            }
            return NoContent();
        }
    }
}
