using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public enum RoleType
    {
        Admin = 1,
        BranchManager = 2,
        Cashier = 3,
        Server = 4,
        Barista = 5
    }

    public class UserRole
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public RoleType Role { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}