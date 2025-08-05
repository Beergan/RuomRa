using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class Branch
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<ApplicationUser> Employees { get; set; } = new List<ApplicationUser>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<WorkShift> WorkShifts { get; set; } = new List<WorkShift>();
    }
}