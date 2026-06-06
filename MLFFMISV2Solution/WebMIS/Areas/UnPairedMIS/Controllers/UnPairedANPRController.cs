using ClosedXML.Excel;
using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.UnPaired.VM;
using DataAndModels.DataRepository.Inception;
using DataAndModels.DataRepository.UnPairedMIS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.UnPairedMIS.Controllers;

[Area("UnPairedMIS")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class UnPairedANPRController : Controller
{
    private readonly UnPairedANPRRepository _repository;

    public UnPairedANPRController(UnPairedANPRRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(UnPairedANPRVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult List(UnPairedANPRVM viewModel) 
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30);
            viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        viewModel.Folder = _repository.List(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                lane_id: viewModel.LaneIDFilter,
                cch_class: viewModel.CCHClassFilter,
                 veh_no: viewModel.VehNoFilter);

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }
}
