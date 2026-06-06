using NeelabhMVCTools.CipherServices;
using WebMIS.AppCodes.ShieldWork;

namespace Website.AppCodes.Startup;

public static class DependencyStartup
{
    public static void AddServices(WebApplicationBuilder builder)
    {
        // project essentials --

        builder.Services.AddScoped<ManageUsers>();
        builder.Services.AddSingleton<ICipherService, CipherService>();

        builder.Services.AddScoped<AppSetupUtility>();

        // applicaton dependency --

    }
}
