using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebMIS.AppCodes.DbContext;

public class AppDbContext : IdentityDbContext<AppUserModel, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        EditAspNetTables(builder);
        EditUniqueConstrations(builder);
    }
    private static void EditUniqueConstrations(ModelBuilder builder)
    {
        // AspNetUser --
        // Update Unique Index on AccountNo, Email and PhoneNumber fileds --
        //builder.Entity<AppUserModel>().HasIndex(o => o.AccountNo).IsUnique();
        //builder.Entity<AppUserModel>().HasIndex(o => o.Email).IsUnique();
        builder.Entity<AppUserModel>().HasIndex(o => o.PhoneNumber).IsUnique();
    }

    private static void EditAspNetTables(ModelBuilder builder)
    {
        builder.Entity<AppUserModel>(entity =>
        {
            entity.ToTable(name: "users", schema: "aspnet");
        });

        builder.Entity<IdentityRole>(entity =>
        {
            entity.ToTable(name: "roles", schema: "aspnet");
        });

        builder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.ToTable(name: "userroles", schema: "aspnet");
            //in case you chagned the TKey type
            //  entity.HasKey(key => new { key.UserId, key.RoleId });
        });

        builder.Entity<IdentityUserClaim<string>>(entity =>
        {
            entity.ToTable(name: "userclaims", schema: "aspnet");
        });

        builder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.ToTable(name: "userlogins", schema: "aspnet");
            //in case you chagned the TKey type
            //  entity.HasKey(key => new { key.ProviderKey, key.LoginProvider });
        });

        builder.Entity<IdentityRoleClaim<string>>(entity =>
        {
            entity.ToTable(name: "roleclaims", schema: "aspnet");
        });

        builder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.ToTable(name: "usertokens", schema: "aspnet");
            //in case you chagned the TKey type
            // entity.HasKey(key => new { key.UserId, key.LoginProvider, key.Name });
        });
    }

}
