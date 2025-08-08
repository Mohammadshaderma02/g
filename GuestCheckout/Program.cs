using GuestCheckout.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;

namespace GuestCheckout
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var supportedCultures = new[] { "en", "ar" };
            var LocalizationOptions = new RequestLocalizationOptions()
                                          .AddSupportedCultures(supportedCultures)
                                          .AddSupportedUICultures(supportedCultures);
            LocalizationOptions.RequestCultureProviders.RemoveAt(0);



            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            builder.Services.AddTransient<ServiceManager>();


            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(10);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });


            var app = builder.Build();

            app.UseRequestLocalization(LocalizationOptions);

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
            app.UseAuthorization();


            app.MapControllerRoute(
                name: "defaultToken",
                pattern: "/{token}",
                defaults: new { controller = "Home", action = "Index" });


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}