using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace stok_envanter_yonetim_mvc.Models
{
    public class Supplier
    {
        [Key]
        public int TedarikciId {get;set;}

        [Required(ErrorMessage = "Firma Adı zorunludur")]
        [StringLength(100)]
        [Display(Name = "Firma Adı")]
        public string FirmAdi {get;set;}=string.Empty;

        [StringLength(100)]
        [Display(Name = "Yetkili kişi")]
        public string? ConctactName {get;set;}

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? TelefonNo {get;set;}

        [StringLength(100)]
        [Display(Name = "E-mail")]
        public string? Email {get;set;}

        public ICollection<Product> Products { get; set; } = new List<Product>();
      

    } 
}