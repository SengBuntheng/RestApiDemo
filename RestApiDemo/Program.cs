using Microsoft.EntityFrameworkCore;
using RestApiDemo.Data;
using RestApiDemo.Services;
using RestApiDemo.Interfaces.Services; // Corrected this using statement

var builder = WebApplication.CreateBuilder(args);

// --- 1. Add services to the container. ---

// Register the DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register all the application services
// This is the part that was missing and caused the error.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISaleService, RestApiDemo.Services.SaleService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- 2. Configure the HTTP request pipeline. ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

