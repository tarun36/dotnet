using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group5ECommerceApp.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required, MaxLength(100)]
        public string? FirstName { get; set; }

        [Required, MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(255)]
        public string? CompanyName { get; set; }

        [Required, MaxLength(100)]
        public string? Country { get; set; }

        [Required, MaxLength(255)]
        public string? Address { get; set; }

        [Required, MaxLength(100)]
        public string? City { get; set; }

        [Required, MaxLength(255)]
        public string? Email { get; set; }

        [Required, MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Shipping { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Total { get; set; }

        public DateTime? CreateDate { get; set; }

        // Navigation properties
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
