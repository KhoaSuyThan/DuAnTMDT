using Microsoft.AspNetCore.Mvc;
using DuAnTMDT.Repositories;
using DuAnTMDT.Models;
using Microsoft.AspNetCore.Authorization;

namespace DuAnTMDT.Areas.Admin.Controllers
{
    [Area("Admin")] // Chỉ định thuộc về vùng Admin
    [Authorize(Roles = "Admin")] // Chỉ cho phép Admin truy cập
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // 1. Danh sách danh mục
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return View(categories);
        }

        // 2. Thêm mới (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 3. Thêm mới (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                await _categoryRepo.AddAsync(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // 4. Sửa (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // 5. Sửa (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                await _categoryRepo.UpdateAsync(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // 6. Xóa (GET) - Hiển thị trang xác nhận xóa
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // 7. Xóa (POST) - Thực hiện xóa thực tế (Yêu cầu 6)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _categoryRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}