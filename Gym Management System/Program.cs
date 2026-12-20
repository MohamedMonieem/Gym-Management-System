using Gym_Management_System.DB_Context;
using Gym_Management_System.Entites;
using Gym_Management_System.Entites.Identity;
using Gym_Management_System.Repos.Classes;
using Gym_Management_System.Repos.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;



namespace Gym_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services Container start from here
            // اى كنترولر عايز انترفيس معين هيتصل على البروجرام يقوله اى حد يطلب منك الانترفيس الفولانى اديله الريبو الفولانى 

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlan, PlanRepo>();  // لو حد طلب منك الانترفيس ده استخدم البلان ريبو 
            builder.Services.AddDbContext<GymDbContext>(options =>      // هنا بفهمه يتصل على انهى داتا بيز 
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );


            // Identity Module Services
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            }
             )
              .AddEntityFrameworkStores<GymDbContext>()
              .AddDefaultTokenProviders();


            #endregion  end 

            var app = builder.Build();

            #region seeding data (plans)
            using (var scope = app.Services.CreateScope())
            {
               var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                if (!dbContext.Plans.Any())
                {
                    dbContext.Plans.AddRange(
                        new Plan
                        {
                            Name = "Basic",
                            Price = 200,
                            Description = "Basic Plan",
                            DurationDate = 30,
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },

                        new Plan
                        {
                            Name = "Premium",
                            Price = 500,
                            Description = "Premium Plan",
                            DurationDate = 90,
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },

                        new Plan
                        {
                            Name = "VIP",
                            Price = 1000,
                            Description = "VIP Plan",
                            DurationDate = 180,
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        }
                    );

                    dbContext.SaveChanges();
                }

            }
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
