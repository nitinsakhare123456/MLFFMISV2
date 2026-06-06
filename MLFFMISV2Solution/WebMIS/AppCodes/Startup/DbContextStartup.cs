using DataAndModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebMIS.AppCodes.DbContext;

namespace Website.AppCodes.Startup;

public class DbContextStartup
{
    public static void SetupDbContext(WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(Info.DbConnection, b => b.MigrationsAssembly("WebMIS"));
        });  // this is set to resolve two async operations queue

        builder.Services.AddIdentity<AppUserModel, IdentityRole>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.SignIn.RequireConfirmedPhoneNumber = false;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromHours(24);
            options.Lockout.MaxFailedAccessAttempts = 5;
        }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

        //Set Default Login / Logout Path and timeout --
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
            options.SlidingExpiration = true;
            options.LoginPath = "/";
            options.LogoutPath = "/";
            options.AccessDeniedPath = "/";
        });

        // logout to user configuration --
        builder.Services.Configure<SecurityStampValidatorOptions>(options => {
            // enables immediate logout, after updating the user's stat.
            options.ValidationInterval = TimeSpan.Zero;
        });

        builder.Services.AddSession(option =>
        {
            option.IdleTimeout = TimeSpan.FromMinutes(15);
        });

    }
}
