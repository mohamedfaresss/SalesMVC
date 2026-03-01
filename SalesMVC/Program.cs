using SalesMVC.Data;
using SalesMVC.Repositories;

namespace SalesMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ===============================
            // Add Services to Container
            // ===============================

            // MVC Services
            builder.Services.AddControllersWithViews();

            // Dependency Injection
            builder.Services.AddSingleton<DapperContext>();
            builder.Services.AddScoped<ProductPriceRepository>();
            builder.Services.AddScoped<CustomerRepository>();
            builder.Services.AddScoped<ProductRepository>();


            var app = builder.Build();

            // ===============================
            // Configure Middleware Pipeline
            // ===============================

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Default Route
            app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");
            app.Run();
        }
    }
}