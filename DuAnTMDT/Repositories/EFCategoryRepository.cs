using Microsoft.EntityFrameworkCore;
using DuAnTMDT.Data;
using DuAnTMDT.Models;

namespace DuAnTMDT.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() => await _context.Categories.ToListAsync();

        public async Task<Category> GetByIdAsync(int id) => await _context.Categories.FindAsync(id);

        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        // THỰC HIỆN YÊU CẦU 6 TẠI ĐÂY
        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products) // Load danh sách Product kèm theo
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                // Xóa tất cả Product thuộc Category này trước
                if (category.Products != null && category.Products.Any())
                {
                    _context.Products.RemoveRange(category.Products);
                }

                // Sau đó mới xóa Category
                _context.Categories.Remove(category);

                await _context.SaveChangesAsync();
            }
        }
    }
}