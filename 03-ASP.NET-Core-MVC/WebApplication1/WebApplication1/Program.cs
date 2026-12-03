using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Repository;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // framwork service :already declare, already register
            // built in service :already declare, need to register
            // Add services to the container.
            builder.Services.AddControllersWithViews(option => {
                option.Filters.Add(new HandleErrorAttribute());
            });
            builder.Services.AddSession(option => { 
                option.IdleTimeout = TimeSpan.FromMinutes(30);
            });
            builder.Services.AddDbContext<Context>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option => {
                option.Password.RequiredLength = 6;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<Context>();
            //custom service "Register B"
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();



            var app = builder.Build();
            #region Custm Middleware "inline middleware"
            //app.Use(async (httpContext, Next) => {
            //    await httpContext.Response.WriteAsync("1)Middleware 1\n");
            //    await Next.Invoke();
            //    await httpContext.Response.WriteAsync("1)Middleware 1-----------\n");

            //});
            //app.Use(async (httpContext, Next) => {
            //    await httpContext.Response.WriteAsync("2)Middleware 2\n");
            //    await Next.Invoke();
            //    await httpContext.Response.WriteAsync("2)Middleware 2-----------\n");
            //});
            //app.Run(async (httpContext) => {
            //    await httpContext.Response.WriteAsync("3)Terminate\n");
            //});
            #endregion
            #region Built in Middleware

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();//Guid
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.MapStaticAssets();

            //Decale & excute
            //naming confination Route (Define rout with name, pattern, default)
            //constring
            //optional segment
            //app.MapControllerRoute("Route1", "R1/{name}/{age:int:range(10,20)}/{color?}",
            //    new { controller = "Route", action = "Method1" });
            //app.MapControllerRoute("Route1", "R2",
            //    new { controller = "Route", action = "Method2" });
            //app.MapControllerRoute("Route1", "{controller=Route}/{action=Method1}");
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Employee}/{action=Index}/{id?}")
                .WithStaticAssets();
            #endregion
            app.Run();
        }
    }
}
