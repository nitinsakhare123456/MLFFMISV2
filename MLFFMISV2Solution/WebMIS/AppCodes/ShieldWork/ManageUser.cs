using DataAndModels;
using Microsoft.AspNetCore.Identity;
using WebMIS.AppCodes.DbContext;

namespace WebMIS.AppCodes.ShieldWork;

public class ManageUsers
{
    private readonly UserManager<AppUserModel> _userManager;
    private readonly SignInManager<AppUserModel> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ManageUsers(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public AppUserModel? CheckUserPassword(string loginId, string password)
    {

        // this methid only validate user name and password and if successfull then return app user object --
        try
        {
            var appUser = GetUserByUserName(loginId);
            if (appUser == null) return null;

            var isValidPassword = _signInManager.UserManager.CheckPasswordAsync(appUser, password).Result;
            if (isValidPassword) return appUser;
            return null;
        }
        catch
        {
            return null;
        }
    }

    public ResultInfo SaveUserProfile(AppUserModel appUser)
    {
        var rInfo = new ResultInfo();   
        var result = _userManager.UpdateAsync(appUser).Result;

        try
        {
            if (result == IdentityResult.Success)
            {
                rInfo.SetSuccess("Profile saved successfully");
            }
            else
            {
                rInfo.SetError("Failed to save officer profile. Please contact to the vendor");
            }
        }
        catch (Exception ex)
        {
            rInfo.SetError(ex.Message);
        }

        return rInfo;
    }

    public ResultInfo CreateUser(AppUserModel appUser, string? password = null, string? assignRole = null)
    {
        var rInfo = new ResultInfo();

        if (password.IsNullOrEmpty())
        {
            // generate password --
            password = GenerateRandomPassword();
        }
        else
        {
            rInfo = PasswordMeetsCriteria(password);
            if (rInfo.HasError) return rInfo;
        }

        IdentityResult result;

        try
        {
            result = _userManager.CreateAsync(appUser, password).Result;

            if (result.Succeeded)
            {
                if (assignRole.IsNotNullOrEmpty())
                {
                    // assign role --
                    if (!CreateRoleIfNotExists(assignRole).HasError)
                    {
                        // assign role --
                        var assignRoleStatus = _userManager.AddToRoleAsync(appUser, assignRole).Result;

                        if (assignRoleStatus.Succeeded)
                        {
                            rInfo.Object = appUser;
                            rInfo.SetSuccess("User created successfully");
                        }
                        else
                        {
                            AddIdentityErrors(result, rInfo);
                            rInfo.SetError("User is created but unable to assign the role");
                        }
                    }
                    else
                    {
                        AddIdentityErrors(result, rInfo);
                        rInfo.SetError("User is created but unable to assign the role");
                    }
                }
            }
            else
            {
                AddIdentityErrors(result, rInfo);
                rInfo.SetError("Unable to create user");
            }

            return rInfo;

        }
        catch (Exception ex)
        {
            return rInfo.SetError(ex.Message);
        }
        
    }

    public static string GenerateRandomPassword(PasswordOptions opts = null)
    {
        opts ??= new PasswordOptions()
        {
            RequiredLength = 8,
            RequiredUniqueChars = 2,
            RequireDigit = true,
            RequireLowercase = true,
            RequireNonAlphanumeric = true,
            RequireUppercase = true
        };

        string[] randomChars = new[] {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",    // uppercase 
                "abcdefghijkmnopqrstuvwxyz",    // lowercase
                "0123456789",                   // digits
                "!@#$()"                        // non-alphanumeric
            };

        var rand = new Random(Environment.TickCount);
        var chars = new List<char>();

        if (opts.RequireUppercase)
            chars.Insert(rand.Next(0, chars.Count),
                randomChars[0][rand.Next(0, randomChars[0].Length)]);

        if (opts.RequireLowercase)
            chars.Insert(rand.Next(0, chars.Count),
                randomChars[1][rand.Next(0, randomChars[1].Length)]);

        if (opts.RequireDigit)
            chars.Insert(rand.Next(0, chars.Count),
                randomChars[2][rand.Next(0, randomChars[2].Length)]);

        if (opts.RequireNonAlphanumeric)
            chars.Insert(rand.Next(0, chars.Count),
                randomChars[3][rand.Next(0, randomChars[3].Length)]);

        for (int i = chars.Count; i < opts.RequiredLength
            || chars.Distinct().Count() < opts.RequiredUniqueChars; i++)
        {
            string rcs = randomChars[rand.Next(0, randomChars.Length)];
            chars.Insert(rand.Next(0, chars.Count),
                rcs[rand.Next(0, rcs.Length)]);
        }

        return new string(chars.ToArray());
    }

    public ResultInfo PasswordMeetsCriteria(string password)
    {
        var rInfo = new ResultInfo();
        bool IsValidPassword = true;

        var validators = _userManager.PasswordValidators;
        foreach (var validator in validators)
        {
            var result = validator.ValidateAsync(_userManager, null, password).Result;

            if (!result.Succeeded)
            {
                IsValidPassword = false;

                if (rInfo.AdditionalItems == null)
                    rInfo.AdditionalItems = new List<string>();

                foreach (var error in result.Errors)
                    rInfo.AdditionalItems.Add(error.Description);
            }
        }

        if (IsValidPassword) rInfo.SetSuccess("valid password");
        else rInfo.SetError("Password does not meet complexity requirements");
        return rInfo;
    }

    public ResultInfo CreateRoleIfNotExists(string roleName)
    {
        var rInfo = new ResultInfo();
        try
        {
            if (_roleManager.RoleExistsAsync(roleName).Result)
            {
                rInfo.SetSuccess("success");
            }
            else
            {
                // Create New Role --
                var role = new IdentityRole
                {
                    Name = roleName
                };

                var result = _roleManager.CreateAsync(role).Result;
                if (result.Succeeded)
                {
                    rInfo.SetSuccess("success");
                }
                else
                {
                    AddIdentityErrors(result, rInfo);
                    rInfo.SetError("Role not created");
                }
            }
        }
        catch { }

        return rInfo;
    }

    private static void AddIdentityErrors(IdentityResult result, ResultInfo resultInfo)
    {
        if (!result.Succeeded)
        {
            resultInfo.AdditionalItems = new List<string>();
            foreach (var error in result.Errors)
                resultInfo.AdditionalItems.Add(error.Description);
        }
    }

    // login --

    public void LoginWithoutPassword(AppUserModel appUser)
    {
        //if (appUser.AllowConurrentLogin) { var x = _userManager.UpdateSecurityStampAsync(appUser).Result; }
        _signInManager.SignInAsync(appUser, isPersistent: false);
    }

    public ResultInfo LoginAttempt(string loginId, string password, bool rememberMe = false)
    {
        var rInfo = new ResultInfo();

        var appUser = GetUserByUserName(loginId);

        if (appUser != null)
        {
            //if (!appUser.IsActive) return rInfo.SetError("User account is inactive");

            if (Info.AllowConurrentLogin) { var x = _userManager.UpdateSecurityStampAsync(appUser).Result; }
            var result = _signInManager.PasswordSignInAsync(appUser.UserName, password, rememberMe, true).Result;

            if (result.Succeeded)
            {
                rInfo.SetSuccess("Login successfull");
                rInfo.Object = appUser;
            }
            else if (result.IsLockedOut || result.IsNotAllowed || result.RequiresTwoFactor)
            {
                if (result.IsLockedOut)
                {
                    rInfo.SetError("Your account is currently locked");
                }
                else if (result.IsNotAllowed)
                {
                    rInfo.SetError("You are not allowed to access the current request");
                }
                else if (result.RequiresTwoFactor)
                {
                    rInfo.SetError("Two factor authentication is requied");
                }
            }
            else
            {
                rInfo.SetError("Invalid Login Attempt");
            }
        }
        else
        {
            rInfo.SetError("Invalid Login Attempt");
        }

        return rInfo;
    }

    public AppUserModel GetUserByUserName(string userName)
    {
        return _userManager.FindByNameAsync(userName).Result;
    }

    public bool Logout(string userName)
    {
        try
        {
            var appUser = GetUserByUserName(userName);
            if (Info.AllowConurrentLogin) { var x = _userManager.UpdateSecurityStampAsync(appUser).Result; }
            _signInManager.SignOutAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }

    public ResultInfo ChangePassword(AppUserModel user, string newPassword)
    {
        var rInfo = new ResultInfo();

        try
        {
            string token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
            var identityResult = _userManager.ResetPasswordAsync(user, token, newPassword).Result;

            if (identityResult.Succeeded)
            {
                if (Info.AllowConurrentLogin) { var x = _userManager.UpdateSecurityStampAsync(user).Result; }
                return rInfo.SetSuccess("Done");
            }
            else
            {
                // add error reason --
                rInfo.AdditionalItems = new List<string>();
                foreach (var item in identityResult.Errors)
                    rInfo.AdditionalItems.Add(item.Description);

                return rInfo.SetError("Failed to reset password");
            }

        }
        catch (Exception ex)
        {
            rInfo.SystemMessage = ex.Message;
            return rInfo.SetError("Failed to change password");
        }

    }

    public ResultInfo ChangePassword(AppUserModel user, string oldPassword, string newPassword)
    {
        var rInfo = new ResultInfo();

        try
        {
            string token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
            var identityResult = _userManager.ChangePasswordAsync(user, oldPassword, newPassword).Result;

            if (identityResult.Succeeded)
            {
                if (Info.AllowConurrentLogin) { var x = _userManager.UpdateSecurityStampAsync(user).Result; }
                return rInfo.SetSuccess("Success");
            }
            else
            {
                // add error reason --
                rInfo.AdditionalItems = new List<string>();
                foreach (var item in identityResult.Errors)
                    rInfo.AdditionalItems.Add(item.Description);

                return rInfo.SetError("Failed to reset password");
            }

        }
        catch (Exception ex)
        {
            rInfo.SystemMessage = ex.Message;
            return rInfo.SetError("Failed to change password");
        }

    }
    public ResultInfo DeleteUser(AppUserModel appUser, string? password = null, string? assignRole = null)
    {
        var rInfo = new ResultInfo();

        

        IdentityResult result;

        try
        {
            result = _userManager.DeleteAsync(appUser).Result;

            if (result.Succeeded)
            {
                rInfo.Object = appUser;
                rInfo.SetSuccess("User created successfully");
            }
            else
            {
                AddIdentityErrors(result, rInfo);
                rInfo.SetError("Unable to create user");
            }

            return rInfo;

        }
        catch (Exception ex)
        {
            return rInfo.SetError(ex.Message);
        }

    }
}
