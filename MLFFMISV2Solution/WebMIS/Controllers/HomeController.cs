using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebMIS.AppCodes.DbContext;
using WebMIS.AppCodes.ShieldWork;
using WebMIS.Models;
using WebMIS.Models.VM;

namespace WebMIS.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ManageUsers _manageUsers;
    private readonly AppSetupUtility _setupUtility;

    public HomeController(ManageUsers manageUsers, AppSetupUtility setupUtility)
    {
        _manageUsers = manageUsers;
        _setupUtility = setupUtility;
    }

    [AllowAnonymous]
    public IActionResult CreateAdmin()
    {
        var rInfo = _setupUtility.CheckAnyUserPresentInDb();
        if (rInfo.HasError) return BadRequest(rInfo.Message);
        rInfo = _setupUtility.CreateFirstAdmin(new CreateAdminModel
        {
            Name = "Administrator",
            Mobile = "1234567890",
            Email = "admin@gmail.com",
            LoginId = "admin",
            Password = "Admin@Mlff2026",
        });

        if (rInfo.HasError) return BadRequest(rInfo.Message);

        return Ok(new
        {
            message = "user created successfully"
        });
    }

    public IActionResult Index()
    {
        return View();
    }
    [HttpGet]
    public IActionResult Login()
    {
        HttpContext.Session.SetString("Username", "");
        return View();
    }

    [HttpPost]
    public IActionResult Login(PortalLoginVM loginVm)
    {
        if (!ModelState.IsValid) return View("Index", loginVm);

        //var appUser = _manageUsers.CheckUserPassword(loginVm.LoginId, loginVm.Password);
        var appUser = _manageUsers.GetUserByUserName(loginVm.LoginId);

        if (appUser == null)
        {
            // error --
            loginVm.Result = new ResultInfo().SetError("Invalid user name or password");
            return View("Index", loginVm);
        }

        else
        {

            // success password check --
            loginVm.RememberMe = false;
            // prevent this time for long token generation --
            var rInfo = _manageUsers.LoginAttempt(loginVm.LoginId, loginVm.Password, loginVm.RememberMe);

            if (rInfo.HasError)
            {
                // error in singin --
                loginVm.Result = new ResultInfo().SetError(rInfo.Message);
                return View("Index", loginVm);
            }


            //_manageUsers.SaveUserProfile(appUser);

            if (appUser.UserType.ToLower() == "SUPERADMIN".ToLower())
            {
                return RedirectToAction("ResidentSuspect", "Dashboard", new { area = "SuperAdmin" });
            }
            else if (appUser.UserType.ToLower() == "ADMIN".ToLower())
            {
                return RedirectToAction("Index", "Dashboard", new { area = "AppIntro" });
            }
            else if (appUser.UserType.ToLower() == "AUDITOR".ToLower())
            {
                return RedirectToAction("List", "AuditANPR", new { area = "AuditMIS" });
            }
           
           
            else
            {
                return RedirectToAction("Index", "cont", new { area = "area1" });
            }


        }
        //if (viewModel.Username.IsNullOrEmpty() == false && viewModel.Password.IsNullOrEmpty() == false)
        //{
        //    if (viewModel.Username == "admin" && viewModel.Password == "Admin@Mlff2026")
        //    {
        //        HttpContext.Session.SetString("Username", viewModel.Username);
        //        HttpContext.Session.SetString("Role", "Admin");
        //        //return RedirectToAction("LivePostIncpANPRData", "Rcpt", new { area = "Reports" });
        //        return RedirectToAction("Index", "Dashboard", new { area = "AppIntro" });
        //    }
        //}
        //if (viewModel.Username == "admin" && viewModel.Password == "AdminPass@2024#")
        //{
        //    HttpContext.Session.SetString("Username", viewModel.Username);
        //    HttpContext.Session.SetString("Role", "Admin");
        //    return RedirectToAction("Index", "PingReport");
        //}

        //viewModel.Error = "Invalid user name or password";

        //return View(viewModel);
    }

    public IActionResult Logout()
    {
        var userName = ViewBag.Info_LoginId;
        _manageUsers.Logout(userName);
        return RedirectToAction("Login");
    }
}
