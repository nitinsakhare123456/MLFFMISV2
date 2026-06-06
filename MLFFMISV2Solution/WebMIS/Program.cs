using DataAndModels.DataRepository.Audit;
using DataAndModels.DataRepository.AuditAnpr;
using DataAndModels.DataRepository.HourlyTrafficANPR;
using DataAndModels.DataRepository.HourlyTrafficRFID;
using DataAndModels.DataRepository.Inception;
using DataAndModels.DataRepository.Paired;
using DataAndModels.DataRepository.PostInception;
using DataAndModels.DataRepository.PostIncpMissing;
using DataAndModels.DataRepository.Reports;
using DataAndModels.DataRepository.UnPairedMIS;
using DataAndModels.DataRepository.UnPairedRFID;
using DataAndModels.DataRepository.WeeklyTrafficANPR;
using DataAndModels.DataRepository.WeeklyTrafficRFID;
using DataAndModels.DataRepository.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using NeelabhMVCTools.CipherServices;
using WebMIS.AppCodes.ShieldWork;
using Website.AppCodes.Startup;

var builder = WebApplication.CreateBuilder(args);

DbContextStartup.SetupDbContext(builder);

// Add services to the container.
//builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddControllersWithViews(config =>
{
    // authorize globally (all controllers and actions) --
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    config.Filters.Add(new AuthorizeFilter(policy));
    config.Filters.Add<AppFirewallFilter>();    // add custom firewall
}).AddRazorRuntimeCompilation();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ManageUsers>();
builder.Services.AddSingleton<ICipherService, CipherService>();
builder.Services.AddScoped<AppSetupUtility>();

builder.Services.AddSingleton<BankReportsRepository>();
builder.Services.AddSingleton<InceptionRFIDRepository>();
builder.Services.AddSingleton<InceptionLidarRepository>();
builder.Services.AddSingleton<InceptionRadarRepository>();
builder.Services.AddSingleton<UnPairedRFIDRepository>();
builder.Services.AddSingleton<UnPairedANPRRepository>();
builder.Services.AddSingleton<InceptionANPRRepository>();
builder.Services.AddSingleton<PostInceptionRFIDRepository>();
builder.Services.AddSingleton<PairedDataRepository>();
builder.Services.AddSingleton<AuditRfidRepository>();
builder.Services.AddSingleton<PostInceptionANPRRepository>();
builder.Services.AddSingleton<PostIncpMissingANPRRepository>();
builder.Services.AddSingleton<PostIncpMissingRFIDRepository>();
builder.Services.AddSingleton<HourlyTrafficANPRRepository>();
builder.Services.AddSingleton<HourlyTrafficRFIDRepository>();
builder.Services.AddSingleton<WeeklyTrafficANPRRepository>();
builder.Services.AddSingleton<WeeklyTrafficRFIDepository>();
builder.Services.AddSingleton<WeeklyTrafficRFIDepository>();
builder.Services.AddSingleton<AuditAnprRepository>();
builder.Services.AddSingleton<AuditNonTollableRepository>();
builder.Services.AddSingleton<ReportsRepository>();
builder.Services.AddSingleton<AuditReportsRepository>();
builder.Services.AddSingleton<UserRepository>();


var app = builder.Build();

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


//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Login}/{id?}");

//app.MapControllerRoute(
//    name: "areas2",
//    pattern: "{area=AppIntro}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");


app.Run();
