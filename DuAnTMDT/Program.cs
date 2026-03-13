using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DuAnTMDT.Data;
using DuAnTMDT.Models;
using DuAnTMDT.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CẤU HÌNH DATABASE ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// --- 2. CẤU HÌNH IDENTITY (Yêu cầu 1, 2, 5) ---
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Cấu hình đường dẫn khi chưa đăng nhập
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// --- 3. ĐĂNG KÝ REPOSITORY (Dependency Injection) ---
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
builder.Services.AddScoped<IProductRepository, EFProductRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- 4. CẤU HÌNH MIDDLEWARE ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Quan trọng: Authentication phải đứng trước Authorization
app.UseAuthentication();
app.UseAuthorization();

// --- 5. SEED DATA (Yêu cầu 2) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Tạo Role và Admin mẫu (Code đã viết ở bước trước)
        // Đảm bảo logic tạo "Admin", "Member" nằm ở đây
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi Seed Data.");
    }
}

// --- 6. CẤU HÌNH ROUTING (Yêu cầu 3) ---
// Route cho Area (Admin) - Phải đặt TRƯỚC route mặc định
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Route mặc định cho người dùng thường
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();