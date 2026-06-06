using DataAndModels;
using DataAndModels.AppData;
using DataAndModels.DataModels.AuditAnpr.VM;
using DataAndModels.DataModels.Dashboard.VM;
using DataAndModels.DataModels.User.VM;
using DataAndModels.DataRepository.User;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NeelabhCoreTools;
using NeelabhCoreTools.SqlClient;
using NeelabhMVCTools.CipherServices;
using NeelabhMVCTools.MVCServices;
using System.Data;
using WebMIS.AppCodes;
using WebMIS.AppCodes.DbContext;
using WebMIS.AppCodes.ShieldWork;

namespace WebMIS.Areas.AppIntro.Controllers;

[Area("AppIntro")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class UserController : MvcController<UserVM>
{
    private readonly UserRepository _repository;
    //private readonly GroupList _groupList;
    private readonly ICipherService _cipherService;
    private readonly ManageUsers _manageUsers;
    private readonly UserManager<AppUserModel> _userManager;

    public UserController(ICipherService cipherService, UserRepository repository, ManageUsers manageUsers, UserManager<AppUserModel> userManager)
    {
        _repository = repository;
        //_groupList = groupList;
        _cipherService = cipherService;
        _manageUsers = manageUsers;
        _userManager = userManager;
    }

    public IActionResult Index(UserVM viewModel)
    {
        viewModel.GroupDropdown = BasicDataItems.UserGroupList();
        //viewModel.Folder = _repository.List(groupId: viewModel.GroupFilter, isActive: viewModel.StatusFilter);
        viewModel = PrepareModelList(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_List", viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new UserVM
        {
            GroupDropdown = BasicDataItems.UserGroupList()
        };

        return PartialView("PartialViews/_Create", viewModel);
    }

    [HttpPost]
    public IActionResult Create(UserVM viewModel)
    {
        //if (viewModel.File.Mobile.IsNotNullOrEmpty() && !viewModel.File.Mobile.IsValid10DigitsMobile()) ModelState.AddModelError("File.Mobile", "Mobile number is invalid!");
        //if (viewModel.File.Email.IsNotNullOrEmpty() && !viewModel.File.Email.IsValidEmail()) ModelState.AddModelError("File.Email", "Email is invalid!");

        //if (!ModelState.IsValid)
        //{
        //    ModelError();
        //    viewModel.GroupDropdown = BasicDataItems.UserGroupList();
        //    return PartialView("PartialViews/_Create", viewModel);
        //}
        string password_Text = viewModel.File.Password;
        string username_Text = viewModel.File.Username;
        var rInfo = _repository.Insert(viewModel.File);
        if (rInfo.HasError) return JsonError(rInfo.Message);

        viewModel.File = _repository.Get(rInfo.Result.ToInt());
        if (viewModel.File == null) return JsonError(MSG_RecordMoved);
        viewModel.File.Username = username_Text;
        viewModel.File.Password = password_Text;

         //string userKey = Tools.RandomString();
         //viewModel.File.UserKey = EncDncString.Encrypt(userKey);
         //viewModel.File.Password = EncDncString.Encrypt(viewModel.File.Password, userKey);
         //var userModel = _userRepository.Get(viewModel.File.UserId);

         var model = new AppUserModel
        {
            AccountNo = viewModel.File.Id,
            Name = viewModel.File.Name,
            PhoneNumber = viewModel.File.Mobile,
            Email = viewModel.File.Email,
            UserName = viewModel.File.Username,
            UserType = viewModel.File.GroupName,
            AddDate = DateTime.Now
        };

         rInfo = _manageUsers.CreateUser(appUser: model, password: password_Text, assignRole: viewModel.File.GroupName);
        
        if (rInfo.HasError)
        {
            return JsonError(rInfo.Message);
        }

        

        viewModel.GroupDropdown = BasicDataItems.UserGroupList();
        PrepareModelList(viewModel);

        return PartialView("PartialViews/_List", viewModel);
    }

    [HttpGet]
    public IActionResult ViewRecord(UserVM viewModel)
    {
        //var viewModel = new UserVM
        //{ 
        //    GroupDropdown = _groupList.GetList(),
        //    File = _repository.Get(id),
        //};
        viewModel.GroupDropdown = BasicDataItems.UserGroupList();
        var rInfo = DecryptModelData(viewModel);
        if (rInfo.HasError) return JsonError(rInfo.Message);

        viewModel.File = _repository.Get(rInfo.Result.ToInt());
        if (viewModel.File == null) return JsonError(MSG_RecordMoved);
        return PartialView("PartialViews/_ViewRecord", viewModel);
    }

    [HttpPost]
    public IActionResult Update(UserVM viewModel)
    {

        //var rInfo = _repository.Update(viewModel.File);
        //if (rInfo.HasError) return JsonError(rInfo.Message);

        //viewModel.GroupDropdown = _groupList.GetList();
        //viewModel.Folder = _repository.List();
        var rInfo = DecryptModelData(viewModel);
        if (rInfo.HasError) return JsonError(rInfo.Message);

        rInfo = _repository.Update(viewModel.File);
        if (rInfo.HasError) return JsonError(rInfo.Message);
        viewModel.GroupDropdown = BasicDataItems.UserGroupList();

        PrepareModelList(viewModel);
        return PartialView("PartialViews/_List", viewModel);
    }

    [HttpPost]
    public IActionResult Delete(UserVM viewModel)
    {
        var rInfo = _repository.Delete(viewModel.File.Id);
        if (rInfo.HasError) return JsonError(rInfo.Message);

        viewModel.GroupDropdown = BasicDataItems.UserGroupList();
        PrepareModelList(viewModel);
        return PartialView("PartialViews/_List", viewModel);
    }
    protected override UserVM PrepareModelList(UserVM viewModel)
    {
        viewModel.UserKey = _cipherService.UserTransKey();

        // Apply filtering logic based on GroupFilter and StatusFilter
        var query = _repository.List().AsQueryable();

        // Filter by GroupFilter if provided
        if (viewModel.GroupFilter.HasValue)
        {
            query = query.Where(item => item.GroupId == viewModel.GroupFilter.Value);
        }

        // Filter by StatusFilter if provided
        if (viewModel.StatusFilter.HasValue)
        {
            query = query.Where(item => item.IsActive == viewModel.StatusFilter.Value);
        }

        // Apply the filtered list to the viewModel
        viewModel.Folder = query.ToList();

        // Encrypt each item's ID
        foreach (var item in viewModel.Folder)
        {
            item.EncId = _cipherService.Encrypt(item.Id.ToString(), viewModel.UserKey);
        }

        // Encrypt the UserKey
        viewModel.UserKey = _cipherService.Encrypt(viewModel.UserKey);

        return viewModel;
    }

    //protected override UserVM PrepareModelList(UserVM viewModel)
    //{
    //    viewModel.UserKey = _cipherService.UserTransKey();

    //    viewModel.Folder = _repository.List();

    //    foreach (var item in viewModel.Folder)
    //    {
    //        item.EncId = _cipherService.Encrypt(item.Id.ToString(), viewModel.UserKey);

    //    }

    //    viewModel.UserKey = _cipherService.Encrypt(viewModel.UserKey);

    //    return viewModel;
    //}

    protected override ResultInfo DecryptModelData(UserVM viewModel)
    {
        var rInfo = new ResultInfo();

        try
        {
            rInfo.Result = _cipherService.Decrypt(viewModel.EncId, viewModel.UserKey);
            if (viewModel.File != null)
                viewModel.File.Id = rInfo.Result.ToInt();
        }
        catch (CipherException ex)
        {
            rInfo.ErrorMessage = ex.Message;
        }

        return rInfo;
    }
}
