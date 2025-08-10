using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group5ECommerceApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(255)]
        public string? Title { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? FullDesc { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Discount { get; set; }

        [MaxLength(255)]
        public string? ImageName { get; set; }

        [Required]
        public bool IsFeatured { get; set; } = false;

        public int? Qty { get; set; }

        // Navigation
        public ICollection<OrderDetail>? OrderDetails { get; set; }
        public ICollection<ProductGallery>? ProductGalleries { get; set; }
    }
}
