using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DuAnTMDT.Repositories;
using DuAnTMDT.Models;
using Microsoft.AspNetCore.Authorization;

namespace DuAnTMDT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        // 1. LIẾT KÊ SẢN PHẨM
        public async Task<IActionResult> Index()
        {
            return View(await _productRepo.GetAllAsync());
        }

        // 2. THÊM MỚI (GET): Hiển thị form trống
        // Hàm này KHÔNG có tham số
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // 3. THÊM MỚI (POST): Xử lý lưu dữ liệu
        // Hàm này có tham số là (Product product) -> Khác với hàm trên
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepo.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }

            // Nếu lỗi: Nạp lại danh mục cho Dropdown
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 4. CHỈNH SỬA (GET): Hiển thị dữ liệu cũ
        // Hàm này có tham số là (int id)
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 5. CHỈNH SỬA (POST): Lưu thay đổi
        // Hàm này có tham số là (Product product) -> Khác với hàm trên (int id)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepo.UpdateAsync(product);
                return RedirectToAction(nameof(Index));
            }

            // Nếu lỗi: Nạp lại danh mục cho Dropdown
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 6. XÓA (GET): Trang xác nhận xóa
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // 7. XÓA (POST): Thực hiện xóa thật
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}