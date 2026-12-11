using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using stok_envanter_yonetim_mvc.Models;

namespace stok_envanter_yonetim_mvc.Data{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Product> Products {get;set;}
        public DbSet<StockMovement> StockMovements {get; set;}
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers {get;set;}

    }

    
}