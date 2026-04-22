
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Helpers;
using SupermarketManagement.Repositories;
using SupermarketManagement.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<SupermarketContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    })
    .AddCookie("CustomerScheme", options =>
    {
        options.LoginPath = "/CustomerAuth/Login";
        options.LogoutPath = "/CustomerAuth/Logout";
        options.AccessDeniedPath = "/CustomerAuth/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<VnPayHelper>();
builder.Services.AddScoped<ProductCostService>();

builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<SupermarketContext>();

        // Thêm cột Username/PasswordHash vào Customers nếu chưa có (fix migration rỗng)
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                          WHERE TABLE_NAME='Customers' AND COLUMN_NAME='Username')
                ALTER TABLE Customers ADD Username nvarchar(max) NULL;
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                          WHERE TABLE_NAME='Customers' AND COLUMN_NAME='PasswordHash')
                ALTER TABLE Customers ADD PasswordHash nvarchar(max) NULL;
        ");

        SeedData.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Seed error.");
    }
}

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();

// Auto-authenticate CustomerScheme for shop routes so User is populated in views
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    if (path.StartsWith("/shop") || path.StartsWith("/cart") || 
        path.StartsWith("/checkout") || path.StartsWith("/myorders") || 
        path.StartsWith("/customerauth") || path.StartsWith("/profile") ||
        path == "/" || path.StartsWith("/home"))
    {
        var result = await context.AuthenticateAsync("CustomerScheme");
        if (result.Succeeded)
            context.User = result.Principal!;
    }
    await next();
});

app.UseAuthorization();

// Shop route (customer-facing, no auth required)
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{action=Index}/{id?}",
    defaults: new { controller = "Shop" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}/{id?}");

app.Run();
