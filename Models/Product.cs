using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace stok_envanter_yonetim_mvc.Models
{
    public class Product
    {
        [Key]
        public int UrunId {get;set;}

        [Required(ErrorMessage = "Ürün Adı zorunludur")]
        [StringLength(150)]
        [Display(Name = "ÜrünAdı")]
        public string UrunAdi {get;set;} = string.Empty;

        [StringLength(50)]
        [Display(Name = "Stok kodu SKU")]
        public string? Sku {get;set;}

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Fiyat 0'dan küçük olamaz")]
        [Display(Name = "Birim Fiyat")]
        public decimal BirimFiyat {get;set;}

        [Range(0,int.MaxValue, ErrorMessage = "Stok 0'dan küçük olamaz")]
        [Display(Name ="Stok Miktarı")]
        public int StokMiktar {get;set;}

        [Range(0,int.MaxValue, ErrorMessage = "Kritik Stok negatif olamaz")]
        [Display(Name ="Kritik Stok Seviyesi")]
        public int MinStok {get;set;} = 5;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Kategori seçimi zorunludur")]
        [Display(Name = "Kategori")]
        public int CategoryId {get;set;}
        public Category? category {get;set;}

        [Display(Name = "Tedarikçi")]
        public int? TedarikciId {get;set;}
        public Supplier? supplier {get;set;}
        public ICollection<StockMovement> StokMovements {get;set;} = new List<StockMovement>();         
    }
}