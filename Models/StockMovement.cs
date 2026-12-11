using System.ComponentModel.DataAnnotations;

namespace stok_envanter_yonetim_mvc.Models
{
    public enum MovementType
    {
        [Display(Name = "Stok Girişi")]
        Giris = 1,

        [Display(Name = "Stok Çıkışı")]
        Cikis = 2
    }

    public class StockMovement
    {
        [Key]

        public int StockMovementId { get; set; }

        [Required(ErrorMessage = "Ürün seçimi zorunludur.")]
        [Display(Name = "Ürün")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        [Display(Name = "İşlem Tipi")]
        public MovementType Type { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        [Display(Name = "Miktar")]
        public int Quantity { get; set; }

        [Display(Name = "İşlem Tarihi")]
        public DateTime MovementDate { get; set; } = DateTime.Now;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
    }
}