using System.ComponentModel.DataAnnotations;

namespace AlgulPeynircilik.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        // Null ise Ana Kategori (Peynirler, Et Grubu vb.), doluysa Alt Kategori (Kahvaltılık, Eritme vb.)
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        public ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}