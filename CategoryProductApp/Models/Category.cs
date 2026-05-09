using System.ComponentModel.DataAnnotations;

namespace CategoryProductApp.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // Path to the uploaded image (stored as a string, not the file itself)
        [Display(Name = "Image")]
        public string? ImagePath { get; set; }

        // Navigation property: one category has many products
        public ICollection<Product> Products { get; set; }
    }
}