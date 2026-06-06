using DataAndModels.AppData;
using DataAndModels.DataModels.AuditAnpr.VM;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.AuditAnpr;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeelabhMVCTools.MVCServices;

namespace WebMIS.Areas.Audit.Controllers;
[Area("AuditMIS")]
[Authorize(Roles = "ADMIN, Auditor")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class AuditANPRController :  MvcController<AuditAnprVM>
{
    private readonly AuditAnprRepository _repository;

    public AuditANPRController(AuditAnprRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(PostInceptionANPRVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }

    public IActionResult AuditANPRNonTollableList(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-60).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
        }

        viewModel.FolderList = _repository.AuditANPRNonTollableList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            cch_class: viewModel.CCHClassFilter,
            veh_no: viewModel.VehNoFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditANPRNonTollableList", viewModel);
    }

    [HttpPost]
    public IActionResult AuditANPR_MarkPT(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPR_MarkPT(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }

    [HttpPost]
    public IActionResult AuditANPR_UndoMarkPT(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPR_UndoMarkPT(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }

    [HttpPost]
    public IActionResult AuditANPR_MakeFake(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPRMarkFake(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }
    [HttpPost]
    public IActionResult AuditANPR_MakeUV(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPRMarkUV(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }
    [HttpPost]
    public IActionResult AuditANPR_UpdateVRN(PostInceptionANPRVM viewModel)
    {
        var rInfo = _repository.AuditANPRUpdate(viewModel, User.Identity.Name.ToString());
        if (rInfo.HasError) return JsonError(rInfo.SystemMessage);
        return Content("Success");
    }

    [HttpPost]
    public IActionResult AuditANPR_MakeOK(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPRMarkOK(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }

    [HttpPost]
    public IActionResult AuditANPR_MakeNonTollable(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        string loginId = User.Identity.Name.ToString().Trim();
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPRMarkNonTollable(PostInceptionId: id, anpr_audit_by: loginId);
            if (rInfo.HasError) return JsonError(rInfo.SystemMessage);
        }
        return Content("Success");
    }

    public IActionResult List(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-60).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
        }

        viewModel.FolderList = _repository.AuditANPRList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            cch_class: viewModel.CCHClassFilter,
            veh_no: viewModel.VehNoFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_List", viewModel);
    }

    public IActionResult AuditANPRUndoList(PostInceptionANPRVM viewModel)
    {
        viewModel.FolderList = _repository.AuditANPRUndoList(audit_by: User.Identity.Name.ToString());

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditANPRUndoList", viewModel);
    }

    [HttpPost]
    public IActionResult AuditANPR_Undo(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.AuditANPR_Undo(PostInceptionId: id, UndoBy: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }

    public IActionResult AuditANPRUVList(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-60).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
        }

        viewModel.FolderList = _repository.AuditANPRUVList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            cch_class: viewModel.CCHClassFilter,
            veh_no: viewModel.VehNoFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditANPRUVList", viewModel);
    }











    [HttpPost]
    public IActionResult AuditANPRUpdate(PostInceptionANPRVM viewModel)
    {

        // insert record --
        //var rInfo = _repository.AuditANPRUpdate(viewModel.File);
        //if (rInfo.HasError) return JsonError(rInfo.Message);
        //ModelState.Clear();
        //viewModel.FolderList = _repository.AuditANPRList(
        //        from_dt: viewModel.FromDateFilter,
        //       to_dt: viewModel.ToDateFilter,
        //       gantry: viewModel.GantryFilter,
        //       lane_id: viewModel.LaneIDFilter,
        //        veh_no: viewModel.VehNoFilter);
        //InitDropDowns(viewModel);

        return PartialView("PartialViews/_List", viewModel);
    }

    [HttpGet]
    public IActionResult AuditANPRMakeOk(PostInceptionANPRVM viewModel)
    {
        return PartialView("PartialViews/_List", viewModel);

        /*
        for (int i = 0; i < viewModel.FolderList.Count; i++)
        {
            if (viewModel.FolderList[i].IsSelected == true)
            {
                string PostInceptionId = viewModel.FolderList[i].PostInceptionId.ToString();
                var rInfo = _repository.AuditANPRMarkOK(PostInceptionId: PostInceptionId, anpr_audit_by: User.Identity.Name.ToString());
                if (rInfo.HasError) return JsonError(rInfo.Message);
            }
        }

        // insert record --
        ModelState.Clear();

        InitDropDowns(viewModel);
        viewModel.FolderList = _repository.AuditANPRList(
                from_dt: viewModel.FromDateFilter,
               to_dt: viewModel.ToDateFilter,
               gantry: viewModel.GantryFilter);

        // insert record --
        //var rInfo = _repository.AuditANPRMarkOK(viewModel.File);
        //if (rInfo.HasError) return JsonError(rInfo.Message);
        //ModelState.Clear();
        //viewModel.Folder = _repository.AuditANPRList(
        //        from_dt: viewModel.FromDateFilter,
        //       to_dt: viewModel.ToDateFilter,
        //       gantry: viewModel.GantryFilter,
        //       lane_id: viewModel.LaneIDFilter,
        //        veh_no: viewModel.VehNoFilter);
        //InitDropDowns(viewModel);

        return PartialView("PartialViews/_List", viewModel);
        */
    }
    [HttpGet]
    public IActionResult AuditANPRMakeFake(PostInceptionANPRVM viewModel)
    {
        return PartialView("PartialViews/_List", viewModel);
        /*
        for (int i = 0; i < viewModel.FolderList.Count; i++)
        {
            if (viewModel.FolderList[i].IsSelected == true)
            {
                string PostInceptionId = viewModel.FolderList[i].PostInceptionId.ToString();
                var rInfo = _repository.AuditANPRMarkFake(PostInceptionId: PostInceptionId, anpr_audit_by: User.Identity.Name.ToString());
                if (rInfo.HasError) return JsonError(rInfo.Message);
            }
        }

        // insert record --
        ModelState.Clear();

        InitDropDowns(viewModel);
        viewModel.FolderList = _repository.AuditANPRList(
                from_dt: viewModel.FromDateFilter,
               to_dt: viewModel.ToDateFilter,
               gantry: viewModel.GantryFilter);

        // insert record --
        //var rInfo = _repository.AuditANPRMarkFake(viewModel.File);
        //if (rInfo.HasError) return JsonError(rInfo.Message);
        //ModelState.Clear();
        //viewModel.Folder = _repository.AuditANPRList(
        //        from_dt: viewModel.FromDateFilter,
        //       to_dt: viewModel.ToDateFilter,
        //       gantry: viewModel.GantryFilter,
        //       lane_id: viewModel.LaneIDFilter,
        //        veh_no: viewModel.VehNoFilter);
        //InitDropDowns(viewModel);

        return PartialView("PartialViews/_List", viewModel);
        */
    }
    [HttpGet]
    public IActionResult AuditANPRMakeNonTollable(PostInceptionANPRVM viewModel)
    {
        return PartialView("PartialViews/_List", viewModel);
        /*
        for (int i = 0; i < viewModel.FolderList.Count; i++)
        {
            if (viewModel.FolderList[i].IsSelected == true)
            {
                string PostInceptionId = viewModel.FolderList[i].PostInceptionId.ToString();
                var rInfo = _repository.AuditANPRMarkNonTollable(PostInceptionId: PostInceptionId, anpr_audit_by: User.Identity.Name.ToString());
                if (rInfo.HasError) return JsonError(rInfo.Message);
            }
        }

        // insert record --
        ModelState.Clear();

        InitDropDowns(viewModel);
        viewModel.FolderList = _repository.AuditANPRList(
                from_dt: viewModel.FromDateFilter,
               to_dt: viewModel.ToDateFilter,
               gantry: viewModel.GantryFilter);

        // insert record --
        //var rInfo = _repository.AuditANPRMarkFake(viewModel.File);
        //if (rInfo.HasError) return JsonError(rInfo.Message);
        //ModelState.Clear();
        //viewModel.Folder = _repository.AuditANPRList(
        //        from_dt: viewModel.FromDateFilter,
        //       to_dt: viewModel.ToDateFilter,
        //       gantry: viewModel.GantryFilter,
        //       lane_id: viewModel.LaneIDFilter,
        //        veh_no: viewModel.VehNoFilter);
        //InitDropDowns(viewModel);

        return PartialView("PartialViews/_List", viewModel);
        */
    }
    protected override AuditAnprVM PrepareModelList(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }

    protected override ResultInfo DecryptModelData(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }

    

    

    

    

    
    

    


    
    public IActionResult ReAuditList(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy 00:00:00").ToDate(); // remove seconds from time
            //viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate(); // remove seconds from time
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30)
                 .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.GantryFilter = "1";
        }

        viewModel.FolderList = _repository.ReAuditANPRList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry: viewModel.GantryFilter,
            lane_id: viewModel.LaneIDFilter,
            veh_no: viewModel.VehNoFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ReAuditList", viewModel);
    }
    [HttpPost]
    public IActionResult ReAuditANPR_MakeOK(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.ReAuditANPRMarkOK(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }
    [HttpPost]
    public IActionResult ReAuditANPR_MakeFake(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.ReAuditANPRMarkFake(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }

    [HttpPost]
    public IActionResult ReAuditANPR_MakeNonTollable(PostInceptionANPRVM viewModel)
    {
        string[] arr = viewModel.Data_Ids.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string id in arr)
        {
            var rInfo = _repository.ReAuditANPRMarkNonTollable(PostInceptionId: id, anpr_audit_by: User.Identity.Name.ToString());
            if (rInfo.HasError) return JsonError(rInfo.Message);
        }
        return Content("Success");
    }
    [HttpPost]
    public IActionResult ReAuditANPR_UpdateVRN(PostInceptionANPRVM viewModel)
    {

        var rInfo = _repository.ReAuditANPRUpdate(viewModel, User.Identity.Name.ToString());
        if (rInfo.HasError) return JsonError(rInfo.SystemMessage);
        return Content("Success");
    }

    
}
