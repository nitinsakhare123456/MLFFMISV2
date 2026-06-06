using DataAndModels.AppData;
using DataAndModels.DataModels.AuditAnpr.VM;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.Audit;
using DataAndModels.DataRepository.AuditAnpr;
using DataAndModels.DataRepository.Inception;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeelabhMVCTools.MVCServices;
using WebMIS.AppCodes;

namespace WebMIS.Areas.Audit.Controllers;
[Area("AuditMIS")]
[Authorize(Roles = "ADMIN, Auditor")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class AuditNonTollableController :  MvcController<AuditAnprVM>
{
    private readonly AuditNonTollableRepository _repository;

    public AuditNonTollableController(AuditNonTollableRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(AuditAnprVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult AuditNonTollableList(AuditAnprVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
            viewModel.GantryFilter = "1";
        }

        viewModel.FolderList = _repository.AuditNonTollableList(
                 from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter);
               

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditNonTollableList", viewModel);
    }


    [HttpGet]
    public IActionResult ViewRecord(string inceptionId, string gantry)
    {
        var viewModel = new AuditAnprVM
        {
            File = _repository.AuditNonTollableGet(inceptionId, gantry),
        };
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        return PartialView("PartialViews/_ViewRecord", viewModel);
    }


    [HttpGet]
    public IActionResult AuditFakeTxn(AuditAnprVM viewModel)
    {
        for (int i = 0; i < viewModel.FolderList.Count; i++)
        {
            if (viewModel.FolderList[i].IsSelected == true)
            {
                string InceptionId= viewModel.FolderList[i].InceptionId.ToString();
                string Gantry = viewModel.FolderList[i].Gantry.ToString();
                    string RejectReason = "fake";
                var rInfo = _repository.AuditNonTollableTxn(InceptionId:InceptionId, Gantry:Gantry, RejectReason:RejectReason);
                if (rInfo.HasError) return JsonError(rInfo.Message);
            }
        }
                
        // insert record --
        ModelState.Clear();

        InitDropDowns(viewModel);
        viewModel.FolderList = _repository.AuditNonTollableList(
                from_dt: viewModel.FromDateFilter,
               to_dt: viewModel.ToDateFilter,
               gantry: viewModel.GantryFilter);

        return PartialView("PartialViews/_AuditNonTollableList", viewModel);
    }
    [HttpGet]
    public IActionResult AuditNonTollableTxn(AuditAnprVM viewModel)
    {
        for (int i = 0; i < viewModel.FolderList.Count; i++)
        {
            if (viewModel.FolderList[i].IsSelected == true)
            {
                string InceptionId = viewModel.FolderList[i].InceptionId.ToString();
                string Gantry = viewModel.FolderList[i].Gantry.ToString();
                string RejectReason = "non-tollable";
                var rInfo = _repository.AuditNonTollableTxn(InceptionId: InceptionId, Gantry: Gantry, RejectReason: RejectReason);
                if (rInfo.HasError) return JsonError(rInfo.Message);
            }
        }
        // insert record --


        ModelState.Clear();

        InitDropDowns(viewModel);
        viewModel.FolderList = _repository.AuditNonTollableList(
                from_dt: viewModel.FromDateFilter,
               to_dt: viewModel.ToDateFilter,
               gantry: viewModel.GantryFilter);

        return PartialView("PartialViews/_AuditNonTollableList", viewModel);
    }
    [HttpPost]
    public IActionResult AuditNonTollableEditClass(AuditAnprVM viewModel)
    {

        // insert record --
        var rInfo = _repository.AuditNonTollableEditClass(viewModel.File);
        if (rInfo.HasError) return JsonError(rInfo.Message);
        ModelState.Clear();
        viewModel.FolderList = _repository.AuditNonTollableList(
               from_dt: viewModel.FromDateFilter,
              to_dt: viewModel.ToDateFilter,
              gantry: viewModel.GantryFilter);
        InitDropDowns(viewModel);

        return PartialView("PartialViews/_AuditNonTollableList", viewModel);
    }

    protected override AuditAnprVM PrepareModelList(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }

    protected override ResultInfo DecryptModelData(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }
}
