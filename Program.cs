using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BlazorAppTOdo.Data;
using BlazorAppTOdo.Components; 

namespace BlazorAppTOdo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("MyAppDbContext");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'MyAppDbContext' not found.");
            }

            builder.Services.AddDbContextFactory<MyAppDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddQuickGridEntityFrameworkAdapter();
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // ثبت سرویس‌های Razor
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            var app = builder.Build();

            // بررسی محیط توسعه و مدیریت استثناها
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint(); // برای کاربرد صحیح در محیط توسعه
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts(); // استفاده از HSTS برای افزایش امنیت
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            // بررسی اینکه فضای نام `BlazorAppTOdo.Components` وجود دارد
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}