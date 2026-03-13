using DuAnTMDT.Models;

namespace DuAnTMDT.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id); // Đây là hàm quan trọng cho yêu cầu 6
    }
}