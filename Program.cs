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
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Trà Xanh Matcha Mịn Màng", Price = 420000, StockQuantity = 5, Description = "Hương vị trà xanh Nhật Bản thượng hạng, xốp mịn thanh mát", ImageUrl = "https://placehold.co/600x400/8FBC8F/FFFFFF/png?text=Matcha+Mousse" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Cupcake Sô Cô La Nhỏ Xinh", Price = 35000, StockQuantity = 15, Description = "Cupcake siêu kute dành cho những tín đồ socola nguyên chất đắng nhẹ", ImageUrl = "https://images.unsplash.com/photo-1576618148400-f54bed99fcfd?w=600" },
            
            // 16 Loại bánh mới thêm vào
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Bánh Mousse Chanh Dây", Price = 45000, StockQuantity = 12, Description = "Vị chua ngọt thanh mát cực kỳ cuốn hút", ImageUrl = "https://placehold.co/600x400/FFDAB9/1F2937/png?text=Mousse+Chanh+Day" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Red Velvet Quyến Rũ", Price = 380000, StockQuantity = 8, Description = "Sắc đỏ quyến rũ với lớp kem phomai nướng béo ngậy", ImageUrl = "https://placehold.co/600x400/DC143C/FFFFFF/png?text=Red+Velvet" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Basque Cheesecake", Price = 65000, StockQuantity = 10, Description = "Bánh phô mai cháy phong cách Tây Ban Nha", ImageUrl = "https://placehold.co/600x400/FFE4B5/8B4513/png?text=Basque+Cheesecake" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Kem Bắp Phô Mai", Price = 320000, StockQuantity = 7, Description = "Vị ngọt dịu của bắp và béo của phô mai hòa quyện", ImageUrl = "https://placehold.co/600x400/FFF8DC/D2691E/png?text=Banh+Kem+Bap" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Bánh Mì Hoa Cúc Pháp", Price = 120000, StockQuantity = 25, Description = "Thơm lừng mùi bơ Pháp và tinh dầu hoa cúc", ImageUrl = "https://placehold.co/600x400/F5DEB3/8B4513/png?text=Banh+Mi+Hoa+Cuc" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Hộp Macaron 6 Vị Pháp", Price = 150000, StockQuantity = 15, Description = "Macaron chuẩn vị Pháp, vỏ giòn nhân dẻo", ImageUrl = "https://placehold.co/600x400/E6E6FA/4B0082/png?text=Macaron+Phap" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Bánh Tart Trứng Bồ Đào Nha", Price = 25000, StockQuantity = 30, Description = "Vỏ ngàn lớp giòn rụm, nhân trứng béo ngậy", ImageUrl = "https://placehold.co/600x400/FFEC8B/CD853F/png?text=Tart+Trung" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Bánh Su Kem Vanilla Xèo", Price = 15000, StockQuantity = 50, Description = "Su kem vỏ giòn bọc lớp kem lạnh tan trong miệng", ImageUrl = "https://placehold.co/600x400/FFFFE0/8B4513/png?text=Su+Kem+Vanilla" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Sinh Nhật Socola 3 Tầng", Price = 650000, StockQuantity = 3, Description = "Danh cho bữa tiệc lớn với ngập tràn socola đen", ImageUrl = "https://placehold.co/600x400/3E2723/FFFFFF/png?text=Socola+3+Tang" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Mousse Xoài Dừa Non", Price = 55000, StockQuantity = 14, Description = "Hương vị nhiệt đới bùng nổ", ImageUrl = "https://placehold.co/600x400/FFD700/8B4513/png?text=Mousse+Xoai" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Kem Tươi Trái Cây Đảo", Price = 420000, StockQuantity = 5, Description = "Kết hợp dâu, kiwi, việt quyết tươi ngon nhất", ImageUrl = "https://placehold.co/600x400/FFB6C1/FFFFFF/png?text=Kem+Trai+Cay" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Cheesecake Trà Xanh Kyoto", Price = 65000, StockQuantity = 10, Description = "Sự kết hợp hoàn hảo giữa cheese và matcha Nhật", ImageUrl = "https://placehold.co/600x400/8FBC8F/FFFFFF/png?text=Matcha+Cheese" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Opera Cổ Điển Pháp", Price = 550000, StockQuantity = 4, Description = "Lớp cà phê dào dạt đan xen bánh hạnh nhân", ImageUrl = "https://placehold.co/600x400/A0522D/FFFFFF/png?text=Opera+Phap" },
            new VyVyStore.Models.Product { CategoryID = cat2.CategoryID, ProductName = "Bông Lan Trứng Muối Phô Mai", Price = 150000, StockQuantity = 20, Description = "Cốt bánh mềm xốp với sốt phô mai tràn viền", ImageUrl = "https://placehold.co/600x400/FF8C00/FFFFFF/png?text=Trung+Muoi" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Trà Đen Macchiato Kem Muối", Price = 340000, StockQuantity = 6, Description = "Xu hướng mới cho người không thích ngọt gắt", ImageUrl = "https://placehold.co/600x400/D2B48C/4B0082/png?text=Tra+Den" },
            new VyVyStore.Models.Product { CategoryID = cat1.CategoryID, ProductName = "Bánh Kem Vương Miện Công Chúa", Price = 580000, StockQuantity = 2, Description = "Bánh kem tone hồng đính vương miện cho bé gái", ImageUrl = "https://placehold.co/600x400/FFC0CB/C71585/png?text=Vuong+Mien" }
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
