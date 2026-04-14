using Microsoft.AspNetCore.Mvc;
using MVCTask.Models;
using MVCTask.Repositories.Interfaces;

namespace MVCTask.Controllers
{
    /// <summary>
    /// ✅ DIP  - يعتمد على IProductRepository (Abstraction) مش Implementation
    /// ✅ SRP  - مسؤول فقط عن HTTP Request/Response لـ Products
    /// </summary>
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;

        // Constructor Injection (DIP)
        public ProductController(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        // GET: /Product
        public async Task<IActionResult> Index(string? search, string? category)
        {
            IEnumerable<Product> products;

            if (!string.IsNullOrWhiteSpace(search))
                products = await _productRepo.SearchAsync(search);
            else if (!string.IsNullOrWhiteSpace(category))
                products = await _productRepo.GetByCategoryAsync(category);
            else
                products = await _productRepo.GetAllAsync();

            ViewBag.Search   = search;
            ViewBag.Category = category;
            return View(products);
        }

        // GET: /Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: /Product/Create
        public IActionResult Create() => View();

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            await _productRepo.AddAsync(product);
            TempData["Success"] = $"Product '{product.Name}' was created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return BadRequest();
            if (!ModelState.IsValid) return View(product);

            await _productRepo.UpdateAsync(product);
            TempData["Success"] = $"Product '{product.Name}' was updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Product/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            await _productRepo.DeleteAsync(id);
            TempData["Success"] = $"Product '{product.Name}' was deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
