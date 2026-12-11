using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using stok_envanter_yonetim_mvc.Data;
using stok_envanter_yonetim_mvc.Models;

namespace stok_envanter_yonetim_mvc.Controllers
{
    public class CategoriesController: Controller
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }
        //Listeleme
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
        //Ekleme sayfası GET 
        public IActionResult Create()
        {
            return View();
        }
        //Ekleme işlemi POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }
        //Düzenleme Sayfası GET
        public async Task<IActionResult> Edit(int? id)//async nedir hepsi için geçerli bir soru
        {
            if(id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if(category == null) return NotFound();
            return View(category);
        }
        //Düzenleme İşlemi Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if(id != category.CategoryId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));//nameof nedir
            }
            return View(category);
        }
        //silme onay sayfası GET
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null) return NotFound();

            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id); //await ne
            if(category == null) return NotFound();
            return View(category);
        }
        //Silme İşlemi Post
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category= await _context.Categories.FindAsync(id);
            if(category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            } 
            return RedirectToAction(nameof(Index));
        }
    }   
}
