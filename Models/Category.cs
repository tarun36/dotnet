using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Group5ECommerceApp.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string? CategoryName { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<Product>? Products { get; set; }
    }
}
