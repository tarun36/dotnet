using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Group5ECommerceApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(255)]
        public string FullName { get; set; } = string.Empty;

    public bool IsAdmin { get; set; } = false;

    public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

    public int? RecoveryCode { get; set; }

    // Profile fields
    [MaxLength(255)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    // Navigation properties
    public ICollection<Order>? Orders { get; set; }
    public ICollection<Cart>? Carts { get; set; }
    }
}
