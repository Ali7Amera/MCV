namespace MVCTask.Repositories.Interfaces
{
    /// <summary>
    /// Generic Repository Interface
    /// ✅ SRP  - مسؤولية واحدة: عمليات CRUD فقط
    /// ✅ OCP  - مفتوح للتوسع، مغلق للتعديل
    /// ✅ LSP  - أي Implementation يقدر يحل محل التاني بدون مشاكل
    /// </summary>
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
