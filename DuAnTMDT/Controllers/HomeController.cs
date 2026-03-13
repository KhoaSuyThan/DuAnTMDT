using Microsoft.AspNetCore.Mvc;
using DuAnTMDT.Repositories;
using DuAnTMDT.Models;

namespace DuAnTMDT.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public HomeController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        // Hiển thị danh sách sản phẩm & Lọc theo Category (Yêu cầu 4)
        public async Task<IActionResult> Index(int? categoryId)
        {
            var products = await _productRepo.GetAllAsync();

            // Nếu có chọn Category, thì lọc danh sách
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
                ViewBag.CurrentCategoryId = categoryId;
            }

            // Lấy danh sách Category để hiện ở Menu bên cạnh
            ViewBag.Categories = await _categoryRepo.GetAllAsync();

            return View(products);
        }

        // Xem chi tiết sản phẩm (Yêu cầu 4)
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }
    }
}