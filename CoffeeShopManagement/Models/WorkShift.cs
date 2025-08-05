using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public enum ShiftType
    {
        Morning = 1,
        Afternoon = 2,
        Evening = 3,
        Night = 4
    }

    public class WorkShift
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ShiftType Type { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public DateTime Date { get; set; }

        public bool IsActive { get; set; } = true;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        [StringLength(200)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<ApplicationUser> Employees { get; set; } = new List<ApplicationUser>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<CheckInOut> CheckInOuts { get; set; } = new List<CheckInOut>();
    }
}