using DataAndModels;
using NeelabhCoreTools.SqlClient;
using System.Data;
using WebMIS.AppCodes.DbContext;

namespace WebMIS.AppCodes.ShieldWork;

public class AppSetupUtility
{
    private readonly ManageUsers _manageUsers;

    public AppSetupUtility(ManageUsers manageUsers)
    {
        _manageUsers = manageUsers;
    }

    public ResultInfo CheckAnyUserPresentInDb()
    {
        // check any user present in aspnet users table --

        var rInfo = new DbTools(Info.DbConnection, CommandType.Text)
        {
            Command = "select top 1 1 from aspnet.users with(nolock)",
        }.ExecuteTable();

        if (rInfo.HasError) return rInfo.SetError("An error occurred"); ;
        if (rInfo.Table == null) return rInfo.SetError("No record not found");

        if (rInfo.Table.Rows.Count == 0) return rInfo.SetSuccess("No user found");

        return rInfo.SetError("User Already present");
    }


    public ResultInfo CreateFirstAdmin(CreateAdminModel model)
    {
        // create first administrator account --

        var rInfo = new ResultInfo();

        try
        {
            model.Mobile = model.Mobile.Trim();
            model.Email = model.Email.Trim().ToLower();

            // validation --
            var errList = new List<string>();
            
            if (model.Mobile == string.Empty) errList.Add("Mobile is required");
            else if (!model.Mobile.IsValid10DigitsMobile()) errList.Add("Invalid mobile no.");
            
            if (model.Email == string.Empty) errList.Add("Email is required");
            else if (!model.Email.IsValidEmail()) errList.Add("Invalid email id");
            
            if (model.LoginId == string.Empty) errList.Add("Login Id is required");
            if (model.Password == string.Empty) errList.Add("Password is required");

            if(errList.Count > 0) { 
                model.Result = new ResultInfo().SetError("Please review the form error(s)");
                model.Result.AdditionalItems = errList;
                return rInfo;
            }

            // create admin a/c --
            rInfo = _manageUsers.CreateUser(new AppUserModel
            {
                //AccountNo = 501,        // fixed for admin user
                UserName = model.LoginId,
                Name = model.Name,
                PhoneNumber = model.Mobile,
                Email = model.Email,
                UserType = "ADMIN",
                AddDate = DateTime.Now,
                //IsActive = true,
                //ForceChangePassword = false,
            }, model.Password, "ADMIN");

            if(rInfo.HasError) return rInfo;
            else return rInfo.SetSuccess("Administrator account has been created successfully");
            
        }
        catch (Exception ex)
        {
            return rInfo.SetError(ex.Message);
        }

    }

    public ResultInfo CreateSuperAdmin(CreateAdminModel model)
    {
        // create first administrator account --

        var rInfo = new ResultInfo();

        try
        {
            model.Mobile = model.Mobile.Trim();
            model.Email = model.Email.Trim().ToLower();

            // validation --
            var errList = new List<string>();

            if (model.Mobile == string.Empty) errList.Add("Mobile is required");
            else if (!model.Mobile.IsValid10DigitsMobile()) errList.Add("Invalid mobile no.");

            if (model.Email == string.Empty) errList.Add("Email is required");
            else if (!model.Email.IsValidEmail()) errList.Add("Invalid email id");

            if (model.LoginId == string.Empty) errList.Add("Login Id is required");
            if (model.Password == string.Empty) errList.Add("Password is required");

            if (errList.Count > 0)
            {
                model.Result = new ResultInfo().SetError("Please review the form error(s)");
                model.Result.AdditionalItems = errList;
                return rInfo;
            }

            // create admin a/c --
            rInfo = _manageUsers.CreateUser(new AppUserModel
            {
                //AccountNo = 501,        // fixed for admin user
                UserName = model.LoginId,
                Name = model.Name,
                PhoneNumber = model.Mobile,
                Email = model.Email,
                UserType = "SUPERADMIN",
                AddDate = DateTime.Now,
                //IsActive = true,
                //ForceChangePassword = false,
            }, model.Password, "SUPERADMIN");

            if (rInfo.HasError) return rInfo;
            else return rInfo.SetSuccess("Super Administrator account has been created successfully");

        }
        catch (Exception ex)
        {
            return rInfo.SetError(ex.Message);
        }

    }
}
