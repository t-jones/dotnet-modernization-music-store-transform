
    using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MvcMusicStore.Models;

    namespace MvcMusicStore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews(options =>
                {

                });

                // Register IDatabaseInitializer for Entity Framework 6
                builder.Services.AddScoped<IDatabaseInitializer<MusicStoreEntities>, SampleData>();

                // Configure ASP.NET Core Identity with SQL Server (replaces Forms Authentication, Membership, Profile, and Role providers)
                var identityConnectionString = builder.Configuration.GetConnectionString("identitydb");
                builder.Services.AddDefaultIdentity<IdentityUser>(options => {
                    options.SignIn.RequireConfirmedAccount = false;
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 7;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.User.RequireUniqueEmail = false;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<IdentityDbContext<IdentityUser>>();

                builder.Services.AddDbContext<IdentityDbContext<IdentityUser>>(options =>
                    options.UseSqlServer(identityConnectionString));

                // Configure cookie authentication (replaces Forms Authentication)
                builder.Services.ConfigureApplicationCookie(options =>
                {
                    options.LoginPath = "/Account/LogOn";
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(2880);
                    options.SlidingExpiration = true;
                });

                //Added Services

                var app = builder.Build();

                // Initialize Entity Framework 6 Database
using (var scope = app.Services.CreateScope())
                {
                    var initializer = scope.ServiceProvider.GetService<IDatabaseInitializer<MusicStoreEntities>>();
                    Database.SetInitializer(initializer);
                }

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                //Added Middleware

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "Default",
                    pattern: "{controller}/{action}/{id?}",
                    defaults: new { controller = "Home", action = "Index" });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }
