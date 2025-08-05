using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class CheckInOut
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int WorkShiftId { get; set; }
        public WorkShift WorkShift { get; set; } = null!;

        public DateTime CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public TimeSpan? WorkDuration { get; set; }

        [StringLength(200)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}