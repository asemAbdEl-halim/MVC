using Microsoft.EntityFrameworkCore;
using MVC.DataSeeding;
using MVC.Profiles;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;
using MVC.Services.Classes;
using MVC.Services.Interfaces;

namespace MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();



            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerServices, TrainerServices>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile(new MappingProfile());
            });

            var app = builder.Build();

            await app.MigrateAndSeed();

            #region Custom Middlware
            //app.Use(async (context, next) =>
            //   {
            //       Console.WriteLine("Hello");
            //       await next();
            //       Console.WriteLine("Bye");
            //}); 
            app.UseMiddleware<CustomMiddlwares.RequestTimingMiddlware>();
            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
