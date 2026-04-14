using MVCTask.Models;

namespace MVCTask.Repositories.Interfaces
{
    /// <summary>
    /// ✅ ISP (Interface Segregation) - interface خاص بـ Product بس
    /// ✅ OCP - بيمتد من IRepository بدون تعديله
    /// </summary>
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetByCategoryAsync(string category);
        Task<IEnumerable<Product>> SearchAsync(string keyword);
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 10);
    }
}
