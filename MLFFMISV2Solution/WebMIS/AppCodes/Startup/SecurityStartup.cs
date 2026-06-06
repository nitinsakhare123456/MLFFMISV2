using System.Security.Authentication;

namespace Website.AppCodes.Startup;

public static class SecurityStartup
{
    public static void AddSecurityBeforeBuildApp(WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(option => {
            option.AddServerHeader = false;
            option.ConfigureHttpsDefaults(s =>
            {
                s.SslProtocols = SslProtocols.Tls12;
            });
        });

        builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);

        builder.Services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(360);
            //options.ExcludedHosts.Add("example.com");
            //options.ExcludedHosts.Add("www.example.com");
        });
    }   

    public static void AddSecurityAfterBuildApp(WebApplication app)
    {
        app.UseExceptionHandler("/Home/Error");

        app.Use(async (context, next) =>
        {
            context.Response.Headers.Add("Server", "");
            context.Response.Headers["Server"] = "";
            context.Response.Headers.Remove("X-Powered-By");
            context.Response.Headers.Add("X-Xss-Protection", "1; mode=block");
            //context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
            //context.Response.Headers.Add("X-Content-Type-Options", "NOSNIFF");
            await next();
        });

        app.UseHsts();
        app.UseHttpsRedirection();
    }
}
