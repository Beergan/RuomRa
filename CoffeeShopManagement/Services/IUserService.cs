using CoffeeShopManagement.Models;

namespace CoffeeShopManagement.Services
{
    public interface IUserService
    {
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<ApplicationUser> CreateUserAsync(ApplicationUser user, string password);
        Task<ApplicationUser> UpdateUserAsync(ApplicationUser user);
        Task<bool> DeleteUserAsync(string id);
        Task<bool> AssignRoleAsync(string userId, RoleType role);
        Task<bool> RemoveRoleAsync(string userId, RoleType role);
        Task<IEnumerable<UserRole>> GetUserRolesAsync(string userId);
        Task<bool> CheckInAsync(string userId, int workShiftId);
        Task<bool> CheckOutAsync(string userId);
        Task<IEnumerable<CheckInOut>> GetUserAttendanceAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    }
}