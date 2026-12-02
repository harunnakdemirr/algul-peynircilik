using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlgulPeynircilik.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Marka bilgisi zorunludur.")]
        [StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Birim/Gramaj bilgisi zorunludur (Örn: 250 gr, 1 kg).")]
        [StringLength(30)]
        public string Unit { get; set; } = "1 kg";

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Range(1, 100000, ErrorMessage = "Fiyat 1 TL ile 100.000 TL arasında olmalıdır.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public bool IsInStock { get; set; } = true;
        public string? ImageUrl { get; set; }

        // 100 gram için Besin Değerleri
        [Range(0, 2000)]
        public int Calories { get; set; } // kcal

        [Range(0, 100)]
        public double Protein { get; set; } // gr

        [Range(0, 100)]
        public double Fat { get; set; } // gr

        [Range(0, 100)]
        public double Carbs { get; set; } // gr

        [Range(0, 50)]
        public double Salt { get; set; } // gr

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}