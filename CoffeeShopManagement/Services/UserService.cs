using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Branch)
                .Include(u => u.UserRoles)
                .Where(u => u.IsActive)
                .ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        {
            return await _context.Users
                .Include(u => u.Branch)
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser> CreateUserAsync(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                return user;
            }
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        public async Task<ApplicationUser> UpdateUserAsync(ApplicationUser user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignRoleAsync(string userId, RoleType role)
        {
            var existingRole = await _context.CustomUserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.Role == role && ur.IsActive);

            if (existingRole != null) return true;

            var userRole = new UserRole
            {
                UserId = userId,
                Role = role,
                IsActive = true
            };

            _context.CustomUserRoles.Add(userRole);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveRoleAsync(string userId, RoleType role)
        {
            var userRole = await _context.CustomUserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.Role == role && ur.IsActive);

            if (userRole == null) return false;

            userRole.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserRole>> GetUserRolesAsync(string userId)
        {
            return await _context.CustomUserRoles
                .Where(ur => ur.UserId == userId && ur.IsActive)
                .ToListAsync();
        }

        public async Task<bool> CheckInAsync(string userId, int workShiftId)
        {
            var existingCheckIn = await _context.CheckInOuts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.WorkShiftId == workShiftId && c.CheckOutTime == null);

            if (existingCheckIn != null) return false; // Already checked in

            var checkIn = new CheckInOut
            {
                UserId = userId,
                WorkShiftId = workShiftId,
                CheckInTime = DateTime.Now
            };

            _context.CheckInOuts.Add(checkIn);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CheckOutAsync(string userId)
        {
            var checkIn = await _context.CheckInOuts
                .Where(c => c.UserId == userId && c.CheckOutTime == null)
                .OrderByDescending(c => c.CheckInTime)
                .FirstOrDefaultAsync();

            if (checkIn == null) return false; // No active check-in

            checkIn.CheckOutTime = DateTime.Now;
            checkIn.WorkDuration = checkIn.CheckOutTime - checkIn.CheckInTime;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CheckInOut>> GetUserAttendanceAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.CheckInOuts
                .Include(c => c.WorkShift)
                .Where(c => c.UserId == userId);

            if (startDate.HasValue)
                query = query.Where(c => c.CheckInTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.CheckInTime <= endDate.Value);

            return await query.OrderByDescending(c => c.CheckInTime).ToListAsync();
        }
    }
}