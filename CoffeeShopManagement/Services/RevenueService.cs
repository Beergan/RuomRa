using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Services
{
    public class RevenueService : IRevenueService
    {
        private readonly ApplicationDbContext _context;

        public RevenueService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RevenueReport> GetDailyRevenueAsync(DateTime date, int? branchId = null)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            return await GenerateRevenueReportAsync(startDate, endDate, branchId);
        }

        public async Task<RevenueReport> GetWeeklyRevenueAsync(DateTime startDate, int? branchId = null)
        {
            var weekStart = startDate.Date;
            var weekEnd = weekStart.AddDays(7);

            return await GenerateRevenueReportAsync(weekStart, weekEnd, branchId);
        }

        public async Task<RevenueReport> GetMonthlyRevenueAsync(int year, int month, int? branchId = null)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            return await GenerateRevenueReportAsync(startDate, endDate, branchId);
        }

        public async Task<RevenueReport> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate, int? branchId = null)
        {
            return await GenerateRevenueReportAsync(startDate.Date, endDate.Date.AddDays(1), branchId);
        }

        public async Task<RevenueReport> GetRevenueByEmployeeAsync(string employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Where(o => o.CreatedByUserId == employeeId && o.Status == OrderStatus.Completed);

            if (startDate.HasValue)
                query = query.Where(o => o.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));

            var orders = await query.ToListAsync();

            return GenerateRevenueReportFromOrders(orders, startDate ?? DateTime.MinValue, endDate ?? DateTime.MaxValue);
        }

        public async Task<RevenueReport> GetRevenueByShiftAsync(int workShiftId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Where(o => o.WorkShiftId == workShiftId && o.Status == OrderStatus.Completed)
                .ToListAsync();

            var shift = await _context.WorkShifts.FindAsync(workShiftId);
            var startDate = shift?.Date ?? DateTime.Today;
            var endDate = startDate.AddDays(1);

            return GenerateRevenueReportFromOrders(orders, startDate, endDate);
        }

        public async Task<IEnumerable<Product>> GetTopSellingProductsAsync(DateTime? startDate = null, DateTime? endDate = null, int count = 10)
        {
            var query = _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status == OrderStatus.Completed);

            if (startDate.HasValue)
                query = query.Where(oi => oi.Order.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(oi => oi.Order.CreatedAt <= endDate.Value.AddDays(1));

            var topProducts = await query
                .GroupBy(oi => oi.Product)
                .Select(g => new
                {
                    Product = g.Key,
                    TotalQuantity = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.TotalPrice)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(count)
                .Select(x => x.Product)
                .ToListAsync();

            return topProducts;
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null, int? branchId = null)
        {
            var query = _context.Orders
                .Where(o => o.Status == OrderStatus.Completed);

            if (startDate.HasValue)
                query = query.Where(o => o.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));

            if (branchId.HasValue)
                query = query.Where(o => o.BranchId == branchId.Value);

            return await query.SumAsync(o => o.Total);
        }

        private async Task<RevenueReport> GenerateRevenueReportAsync(DateTime startDate, DateTime endDate, int? branchId = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.CreatedByUser)
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate && o.Status == OrderStatus.Completed);

            if (branchId.HasValue)
                query = query.Where(o => o.BranchId == branchId.Value);

            var orders = await query.ToListAsync();

            return GenerateRevenueReportFromOrders(orders, startDate, endDate);
        }

        private RevenueReport GenerateRevenueReportFromOrders(IEnumerable<Order> orders, DateTime startDate, DateTime endDate)
        {
            var report = new RevenueReport
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalOrders = orders.Count(),
                TotalRevenue = orders.Sum(o => o.Total)
            };

            if (report.TotalOrders > 0)
            {
                report.AverageOrderValue = report.TotalRevenue / report.TotalOrders;
            }

            // Revenue by payment method
            report.RevenueByPaymentMethod = orders
                .Where(o => o.PaymentMethod.HasValue)
                .GroupBy(o => o.PaymentMethod!.Value.ToString())
                .ToDictionary(g => g.Key, g => g.Sum(o => o.Total));

            // Revenue by product
            report.RevenueByProduct = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.Product.Name)
                .ToDictionary(g => g.Key, g => g.Sum(oi => oi.TotalPrice));

            // Orders by employee
            report.OrdersByEmployee = orders
                .GroupBy(o => o.CreatedByUser.FullName)
                .ToDictionary(g => g.Key, g => g.Count());

            return report;
        }
    }
}