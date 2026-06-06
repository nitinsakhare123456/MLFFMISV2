using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace DataAndModels;

public  static class Info
{
    public static bool AllowConurrentLogin = false;
    public static string DbConnection { get; set; }

    static Info()
    {
        // Database Connection --
        DbConnection = GetConnection();
    }

    private static string GetConnection()
    {
        IConfigurationBuilder builder = new ConfigurationBuilder();
        builder.AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"));
        var root = builder.Build();
        return root.GetConnectionString("AppConnection");
    }

    //public static async Task<IActionResult> GetImage(string url)
    //{
    //    using var httpClient = new HttpClient();

    //    byte[] bytes = await httpClient.GetByteArrayAsync(url);

    //    return new FileContentResult(bytes, "image/jpeg");
    //}
}
