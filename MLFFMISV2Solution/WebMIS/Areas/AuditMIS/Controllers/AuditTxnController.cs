using DataAndModels.AppData;
using DataAndModels.DataModels.AuditAnpr.VM;
using DataAndModels.DataModels.Inception.VM;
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
public class AuditTxnController :  MvcController<AuditAnprVM>
{
    private readonly AuditAnprRepository _repository;

    public AuditTxnController(AuditAnprRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(AuditAnprVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult List(AuditAnprVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30);
            //viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        viewModel.Folder = _repository.List(
                 from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                lane_id: viewModel.LaneIDFilter,
                 veh_no: viewModel.VehNoFilter);
               

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_List", viewModel);
    }
    [HttpGet]
    public IActionResult ViewRecord(string inceptionId, string gantry)
    {
        var viewModel = new AuditAnprVM
        {
            File = _repository.Get(inceptionId, gantry),
           
        };
        return PartialView("PartialViews/_ViewRecord", viewModel);
    }
    [HttpPost]
    public IActionResult AuditANPRTxn(AuditAnprVM viewModel)
    {
        
        // insert record --
        var rInfo = _repository.AuditANPRTxn(viewModel.File);
        if (rInfo.HasError) return JsonError(rInfo.Message);
        ModelState.Clear();
        // reload record --
        viewModel.File = _repository.GetNextRecord(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                lane_id: viewModel.LaneIDFilter,
                 veh_no: viewModel.VehNoFilter);


        InitDropDowns(viewModel);

        return PartialView("PartialViews/_ViewRecord", viewModel);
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
