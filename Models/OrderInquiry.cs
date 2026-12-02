using System.ComponentModel.DataAnnotations;

namespace AlgulPeynircilik.Models
{
    public class OrderInquiry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad Soyad en az 3 karakter olmalıdır.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "İstediğiniz ürünleri yazmalısınız.")]
        [StringLength(500, ErrorMessage = "Sipariş detayı en fazla 500 karakter olabilir.")]
        public string RequestedItems { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teslimat türü seçiniz.")]
        public string DeliveryType { get; set; } = "Dükkandan Teslim (Gel-Al)";

        [StringLength(300)]
        public string? Note { get; set; }

        public string Status { get; set; } = "Bekliyor";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}