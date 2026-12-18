using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using stok_envanter_yonetim_mvc.Data;
using stok_envanter_yonetim_mvc.Models;

namespace stok_envanter_yonetim_mvc.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _context;

        public SuppliersController (AppDbContext context)
        {
            _context = context;
        }
        //listeleme
        public async Task<IActionResult> Index()
        {
            var suppliers = await _context.Suppliers.ToListAsync();
            return View(suppliers);
        }
        //ekleme sayfası get
        public IActionResult Create()
        {
            return View();
        }
        //ekleme işlemi post 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create (Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));//redirect to action sor 
                
            }
            return View(supplier);
        } 
        //düzenleme sayfası get 
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null ) return NotFound();

            var supplier = await _context.Suppliers.FindAsync(id);
            if(supplier == null) return NotFound();
            return View(supplier);
        }  
        //düzenleme işlemi post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier supplier)
        {
            if(id!= supplier.TedarikciId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        } 
        //silme onay sayfası get
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null ) return NotFound();
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s=>s.TedarikciId == id);
            if(supplier == null) return NotFound();

            return View(supplier);
            
        }
        //silme işlemi post 
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if(supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
            
        }
    
    }

}
