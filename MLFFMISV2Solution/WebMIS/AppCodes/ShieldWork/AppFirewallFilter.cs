using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebMIS.AppCodes.DbContext;

namespace WebMIS.AppCodes.ShieldWork;

public class AppFirewallFilter : ActionFilterAttribute
{
    private readonly ManageUsers _manageUsers;
    private readonly SignInManager<AppUserModel> _signInManager;
  
    public AppFirewallFilter(ManageUsers manageUsers, SignInManager<AppUserModel> signInManager)
    {
        _manageUsers = manageUsers;
        _signInManager = signInManager;
       
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        //-- disable back press after logout --
        context.HttpContext.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        context.HttpContext.Response.Headers["Expires"] = "-1";
        context.HttpContext.Response.Headers["Pragma"] = "no-cache";
        

        var userRouteData = new UserRouteData
        {
            Area = context?.ActionDescriptor?.RouteValues["area"],
            Controller = (string)context.RouteData.Values["controller"],
            Action = (string)context.RouteData.Values["action"],
        };

        if (context.HttpContext.User.Identity.IsAuthenticated)
        {
            // find user by user name --
            string loginName = context.HttpContext.User.Identity.Name;
            var appUser = _manageUsers.GetUserByUserName(loginName);
            if (appUser == null)
            {
                _signInManager.SignOutAsync();
                context.Result = new RedirectResult("/");
                return;
            }
            else
            {
                //if (!appUser.IsActive)
                //{
                    //_signInManager.SignOutAsync();
                    //context.Result = new RedirectResult("/");
                    //return;
                //}

                // save user activity --
                //appUser.LastActivity = DateTime.Now;
                //appUser.LastAccessUrl = $"{userRouteData.Area}/{userRouteData.Controller}/{userRouteData.Action}";
                //_manageUsers.SaveUserProfile(appUser);

                // keep logged user information in ViewBag --
                var controllerRef = context.Controller as Controller;  // controller reference 
                controllerRef.ViewBag.Info_AreaName = userRouteData.Area;
                controllerRef.ViewBag.Info_ControllerName = userRouteData.Controller;
                controllerRef.ViewBag.Info_ActionName = userRouteData.Action;

                ////controllerRef.ViewBag.Info_AccountNo = appUser.AccountNo;
                controllerRef.ViewBag.Info_LoginId = appUser.UserName;
                //controllerRef.ViewBag.Info_ProfileName = appUser.Name;
                ////controllerRef.ViewBag.Info_ProfileImg = appUser.ProfileImg;
                //controllerRef.ViewBag.Info_Mobile = appUser.PhoneNumber;
               controllerRef.ViewBag.Info_UserType = appUser.UserType;

               

            }
        }
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        base.OnActionExecuted(context);
    }
}
