using CoffeeShopManagement.Models;

namespace CoffeeShopManagement.Services
{
    public class RevenueReport
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Dictionary<string, decimal> RevenueByPaymentMethod { get; set; } = new();
        public Dictionary<string, decimal> RevenueByProduct { get; set; } = new();
        public Dictionary<string, int> OrdersByEmployee { get; set; } = new();
    }

    public interface IRevenueService
    {
        Task<RevenueReport> GetDailyRevenueAsync(DateTime date, int? branchId = null);
        Task<RevenueReport> GetWeeklyRevenueAsync(DateTime startDate, int? branchId = null);
        Task<RevenueReport> GetMonthlyRevenueAsync(int year, int month, int? branchId = null);
        Task<RevenueReport> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate, int? branchId = null);
        Task<RevenueReport> GetRevenueByEmployeeAsync(string employeeId, DateTime? startDate = null, DateTime? endDate = null);
        Task<RevenueReport> GetRevenueByShiftAsync(int workShiftId);
        Task<IEnumerable<Product>> GetTopSellingProductsAsync(DateTime? startDate = null, DateTime? endDate = null, int count = 10);
        Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null, int? branchId = null);
    }
}