using AlgulPeynircilik.Data;
using AlgulPeynircilik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AlgulPeynircilik.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Yönetim Paneli Ana Ekranı: Ürünler + Gelen Sipariş Talepleri
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ThenInclude(c => c!.ParentCategory)
                .OrderBy(p => p.Category!.Name)
                .ThenBy(p => p.Name)
                .ToListAsync();

            var orders = await _context.OrderInquiries
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            ViewBag.Orders = orders;
            return View(products);
        }

        private async Task LoadCategoriesDropDown(int? selectedId = null)
        {
            var categories = await _context.Categories
                .Include(c => c.ParentCategory)
                .OrderBy(c => c.ParentCategoryId)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var items = categories.Select(c => new
            {
                c.Id,
                DisplayName = c.ParentCategory != null ? $"{c.ParentCategory.Name} -> {c.Name}" : c.Name
            }).ToList();

            ViewBag.CategoryId = new SelectList(items, "Id", "DisplayName", selectedId);
        }

        // Yeni Ürün Ekle (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesDropDown();
            return View(new Product { IsInStock = true, Unit = "500 gr" });
        }

        // Yeni Ürün Ekle (POST + CRUD)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesDropDown(product.CategoryId);
                return View(product);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Yeni ürün başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ürün Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            await LoadCategoriesDropDown(product.CategoryId);
            return View(product);
        }

        // Ürün Düzenle (POST + CRUD)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadCategoriesDropDown(product.CategoryId);
                return View(product);
            }

            _context.Update(product);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Ürün bilgileri ve fiyatı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ürün Sil (POST + CRUD)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Ürün silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Sipariş Talebi Durum Güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.OrderInquiries.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Sipariş durumu güncellendi.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Sipariş Talebi Sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.OrderInquiries.FindAsync(id);
            if (order != null)
            {
                _context.OrderInquiries.Remove(order);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Sipariş talebi silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}