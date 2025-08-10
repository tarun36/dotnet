using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group5ECommerceApp.Models
{
    public class ProductGallery
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [MaxLength(255)]
        public string? ImageName { get; set; }

        [Required]
        public bool IsMainImage { get; set; } = false;
    }
}
