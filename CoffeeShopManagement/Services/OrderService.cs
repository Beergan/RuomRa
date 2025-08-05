using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductService _productService;

        public OrderService(ApplicationDbContext context, IProductService productService)
        {
            _context = context;
            _productService = productService;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Include(o => o.Branch)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Include(o => o.Branch)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            order.OrderNumber = await GenerateOrderNumberAsync();
            order.CreatedAt = DateTime.UtcNow;
            
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return false;

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Where(o => o.Status == status)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.CreatedByUserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> AddOrderItemAsync(int orderId, OrderItem orderItem)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null || order.Status != OrderStatus.Pending) return false;

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);
            if (product == null || !product.IsAvailable || product.StockQuantity < orderItem.Quantity) 
                return false;

            orderItem.OrderId = orderId;
            orderItem.UnitPrice = product.Price;
            orderItem.TotalPrice = orderItem.UnitPrice * orderItem.Quantity;
            orderItem.CreatedAt = DateTime.UtcNow;

            _context.OrderItems.Add(orderItem);

            // Update product stock
            await _productService.UpdateStockAsync(orderItem.ProductId, -orderItem.Quantity);

            // Recalculate order total
            await RecalculateOrderTotalAsync(orderId);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveOrderItemAsync(int orderItemId)
        {
            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .FirstOrDefaultAsync(oi => oi.Id == orderItemId);

            if (orderItem == null || orderItem.Order.Status != OrderStatus.Pending) return false;

            // Restore product stock
            await _productService.UpdateStockAsync(orderItem.ProductId, orderItem.Quantity);

            _context.OrderItems.Remove(orderItem);

            // Recalculate order total
            await RecalculateOrderTotalAsync(orderItem.OrderId);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;
            if (status == OrderStatus.Completed)
            {
                order.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProcessPaymentAsync(int orderId, PaymentMethod paymentMethod)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.PaymentMethod = paymentMethod;
            order.Status = OrderStatus.Completed;
            order.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateOrderNumberAsync()
        {
            var today = DateTime.Today;
            var orderCount = await _context.Orders
                .CountAsync(o => o.CreatedAt.Date == today);

            return $"{today:yyyyMMdd}-{(orderCount + 1):D4}";
        }

        public async Task<decimal> CalculateOrderTotalAsync(int orderId)
        {
            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            var subtotal = orderItems.Sum(oi => oi.TotalPrice);
            var tax = subtotal * 0.1m; // 10% tax
            var total = subtotal + tax;

            return total;
        }

        private async Task RecalculateOrderTotalAsync(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return;

            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            order.SubTotal = orderItems.Sum(oi => oi.TotalPrice);
            order.Tax = order.SubTotal * 0.1m; // 10% tax
            order.Total = order.SubTotal + order.Tax;
        }
    }
}