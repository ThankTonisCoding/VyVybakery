using Microsoft.EntityFrameworkCore;
using VyVyStore.Data;
using VyVyStore.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    context.Database.Migrate();

    if (!context.Categories.Any())
    {
        var cat1 = new VyVyStore.Models.Category { CategoryName = "Bánh Sinh Nhật", Description = "Bánh sinh nhật thơm ngon hảo hạng" };
        var cat2 = new VyVyStore.Models.Category { CategoryName = "Bánh Ngọt Dùng Hàng Ngày", Description = "Cupcake, tiramisu, su kem" };
        context.Categories.AddRange(cat1, cat2);
        context.SaveChanges();

        context.Products.AddRange(
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Kem Dâu Tây Hokkaido", Price = 350000, StockQuantity = 10, Description = "Bánh kem cốt vani tươi mát phủ đầy dâu tây Đà Lạt và kem Hokkaido", ImageUrl = "https://images.unsplash.com/photo-1558961363-fa8fdf82db35?w=600" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Tiramisu Cacao Cổ Điển", Price = 55000, StockQuantity = 20, Description = "Tiramisu mềm mịn, đậm đà hương vị cacao và cà phê espresso nguyên bản Ý", ImageUrl = "https://images.unsplash.com/photo-1571115177098-24ec42ed204d?w=600" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Trà Xanh Matcha Mịn Màng", Price = 420000, StockQuantity = 5, Description = "Hương vị trà xanh Nhật Bản thượng hạng, xốp mịn thanh mát", ImageUrl = "https://images.unsplash.com/photo-1464349095431-e9a21285e5f3?w=600" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Cupcake Sô Cô La Nhỏ Xinh", Price = 35000, StockQuantity = 15, Description = "Cupcake siêu kute dành cho những tín đồ socola nguyên chất đắng nhẹ", ImageUrl = "https://images.unsplash.com/photo-1576618148400-f54bed99fcfd?w=600" }
        );
        context.SaveChanges();
    }
    
    if (!context.Users.Any())
    {
        authService.RegisterAsync(new VyVyStore.Models.User { FullName = "Admin Quản Trị", Email = "admin@vyvy.com", Role = "Admin", Phone = "0987654321" }, "Admin@123").Wait();
        authService.RegisterAsync(new VyVyStore.Models.User { FullName = "Khách Hàng Xịn", Email = "khach@gmail.com", Role = "Customer", Address = "Q1, HCM" }, "Khach@123").Wait();
    }
}

app.Run();
