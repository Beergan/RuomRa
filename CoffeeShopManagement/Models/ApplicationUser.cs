using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? EmployeeId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        public bool IsActive { get; set; } = true;

        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }

        // Navigation properties
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<WorkShift> WorkShifts { get; set; } = new List<WorkShift>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<CheckInOut> CheckInOuts { get; set; } = new List<CheckInOut>();
    }
}