using System.Diagnostics;
using AlgulPeynircilik.Data;
using AlgulPeynircilik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlgulPeynircilik.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Ana Sayfa: Ana kategorileri ve öne çıkan ürünleri gösterir
        public async Task<IActionResult> Index()
        {
            var mainCategories = await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.Id)
                .ToListAsync();

            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsInStock)
                .Take(6)
                .ToListAsync();

            ViewBag.FeaturedProducts = featuredProducts;
            return View(mainCategories);
        }

        // Kategori & Alt Kategori Kataloğu + Besin Değeri Filtreleri
        public async Task<IActionResult> Catalog(
            int? categoryId,
            string? search,
            int? minCalories,
            int? maxCalories,
            double? minProtein,
            double? maxProtein,
            double? minFat,
            double? maxFat,
            double? minCarbs,
            double? maxCarbs,
            double? minSalt,
            double? maxSalt)
        {
            var mainCategories = await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.Id)
                .ToListAsync();

            ViewBag.MainCategories = mainCategories;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.Search = search;
            ViewBag.MinCalories = minCalories;
            ViewBag.MaxCalories = maxCalories;
            ViewBag.MinProtein = minProtein;
            ViewBag.MaxProtein = maxProtein;
            ViewBag.MinFat = minFat;
            ViewBag.MaxFat = maxFat;
            ViewBag.MinCarbs = minCarbs;
            ViewBag.MaxCarbs = maxCarbs;
            ViewBag.MinSalt = minSalt;
            ViewBag.MaxSalt = maxSalt;

            Category? selectedCategory = null;
            List<int> targetCategoryIds = new();

            if (categoryId.HasValue)
            {
                selectedCategory = await _context.Categories
                    .Include(c => c.SubCategories)
                    .Include(c => c.ParentCategory)
                    .FirstOrDefaultAsync(c => c.Id == categoryId.Value);

                if (selectedCategory != null)
                {
                    targetCategoryIds.Add(selectedCategory.Id);
                    foreach (var sub in selectedCategory.SubCategories)
                    {
                        targetCategoryIds.Add(sub.Id);
                    }
                }
            }

            ViewBag.SelectedCategory = selectedCategory;

            var productsQuery = _context.Products
                .Include(p => p.Category)
                .ThenInclude(c => c!.ParentCategory)
                .AsQueryable();

            if (targetCategoryIds.Any())
            {
                productsQuery = productsQuery.Where(p => targetCategoryIds.Contains(p.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Name.ToLower().Contains(term) ||
                    p.Brand.ToLower().Contains(term) ||
                    p.Category!.Name.ToLower().Contains(term));
            }

            if (minCalories.HasValue) productsQuery = productsQuery.Where(p => p.Calories >= minCalories.Value);
            if (maxCalories.HasValue) productsQuery = productsQuery.Where(p => p.Calories <= maxCalories.Value);

            if (minProtein.HasValue) productsQuery = productsQuery.Where(p => p.Protein >= minProtein.Value);
            if (maxProtein.HasValue) productsQuery = productsQuery.Where(p => p.Protein <= maxProtein.Value);

            if (minFat.HasValue) productsQuery = productsQuery.Where(p => p.Fat >= minFat.Value);
            if (maxFat.HasValue) productsQuery = productsQuery.Where(p => p.Fat <= maxFat.Value);

            if (minCarbs.HasValue) productsQuery = productsQuery.Where(p => p.Carbs >= minCarbs.Value);
            if (maxCarbs.HasValue) productsQuery = productsQuery.Where(p => p.Carbs <= maxCarbs.Value);

            if (minSalt.HasValue) productsQuery = productsQuery.Where(p => p.Salt >= minSalt.Value);
            if (maxSalt.HasValue) productsQuery = productsQuery.Where(p => p.Salt <= maxSalt.Value);

            var products = await productsQuery
                .OrderBy(p => p.Category!.ParentCategoryId ?? p.CategoryId)
                .ThenBy(p => p.Category!.Name)
                .ThenBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }

        // Ürün Detay ve Tam Besin Değerleri Sayfası
        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .ThenInclude(c => c!.ParentCategory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // Müşteri Sipariş / Talep Formu (GET)
        [HttpGet]
        public IActionResult Order()
        {
            return View(new OrderInquiry());
        }

        // Müşteri Sipariş / Talep Formu (POST + Validation)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Order(OrderInquiry inquiry)
        {
            if (!ModelState.IsValid)
            {
                return View(inquiry);
            }

            inquiry.Status = "Bekliyor";
            inquiry.CreatedAt = DateTime.Now;

            _context.OrderInquiries.Add(inquiry);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sipariş/talep kaydınız alındı. Algül Peynircilik en kısa sürede sizinle iletişime geçecektir.";
            return RedirectToAction(nameof(Order));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}