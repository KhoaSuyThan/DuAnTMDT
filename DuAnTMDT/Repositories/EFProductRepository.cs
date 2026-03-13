using Microsoft.EntityFrameworkCore;
using DuAnTMDT.Data;
using DuAnTMDT.Models;

namespace DuAnTMDT.Repositories
{
    public class EFProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        // Constructor để nhận database context từ hệ thống
        public EFProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách tất cả sản phẩm (bao gồm thông tin Category để hiển thị tên loại)
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        // Lấy chi tiết một sản phẩm theo ID
        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category)
                                         .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Thêm sản phẩm mới
        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        // Cập nhật thông tin sản phẩm
        public async Task UpdateAsync(Product product)
        {
            _context.Update(product);
            await _context.SaveChangesAsync();
        }

        // Xóa sản phẩm
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}