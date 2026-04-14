using MVCTask.Models;
using MVCTask.Repositories.Interfaces;

namespace MVCTask.Repositories.Implementations
{
    /// <summary>
    /// ✅ SRP  - مسؤوليته فقط: بيجيب ويحفظ Products من المخزن
    /// ✅ LSP  - بيطبق IProductRepository بالكامل → يُستبدل بـ EF repo بدون تغيير في Controllers
    /// ✅ DIP  - Controllers تعتمد على Interface مش على هذا الكلاس
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        // In-Memory Store (استبداله بـ DbContext بسهولة)
        private static readonly List<Product> _products = new()
        {
            new Product { Id=1, Name="Laptop Pro",     Description="High-performance laptop", Price=1299.99m, Stock=25, Category="Electronics" },
            new Product { Id=2, Name="Wireless Mouse", Description="Ergonomic wireless mouse",  Price=29.99m,  Stock=100,Category="Accessories" },
            new Product { Id=3, Name="USB-C Hub",      Description="7-in-1 USB-C hub",          Price=49.99m,  Stock=5,  Category="Accessories" },
            new Product { Id=4, Name="4K Monitor",     Description="27-inch 4K display",        Price=599.99m, Stock=15, Category="Electronics" },
            new Product { Id=5, Name="Mechanical Kbd", Description="RGB mechanical keyboard",  Price=89.99m,  Stock=40, Category="Accessories" },
        };
        private static int _nextId = 6;

        public Task<IEnumerable<Product>> GetAllAsync()
            => Task.FromResult<IEnumerable<Product>>(_products);

        public Task<Product?> GetByIdAsync(int id)
            => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

        public Task AddAsync(Product entity)
        {
            entity.Id = _nextId++;
            entity.CreatedAt = DateTime.UtcNow;
            _products.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product entity)
        {
            var idx = _products.FindIndex(p => p.Id == entity.Id);
            if (idx >= 0) _products[idx] = entity;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null) _products.Remove(product);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(int id)
            => Task.FromResult(_products.Any(p => p.Id == id));

        public Task<IEnumerable<Product>> GetByCategoryAsync(string category)
            => Task.FromResult<IEnumerable<Product>>(
                _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)));

        public Task<IEnumerable<Product>> SearchAsync(string keyword)
            => Task.FromResult<IEnumerable<Product>>(
                _products.Where(p =>
                    p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        public Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 10)
            => Task.FromResult<IEnumerable<Product>>(
                _products.Where(p => p.Stock <= threshold));
    }
}
