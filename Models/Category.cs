using System.ComponentModel.DataAnnotations;
namespace stok_envanter_yonetim_mvc.Models
{
    public class Category
    {
        [Key]

        public int CategoryId {get; set;}

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Kategori Adı")]
        public string Name {get; set;} = string.Empty;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string ?Aciklama {get;set;}
        public ICollection<Product> Products {get; set;} = new List<Product>();    
        
    }
}