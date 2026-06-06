    using ClosedXML.Excel;
using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.Inception;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.Inception.Controllers;

[Area("InceptionMIS")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class RadarController : Controller
{
    private readonly InceptionRadarRepository _repository;

    public RadarController(InceptionRadarRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(InceptionRadarVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult List(InceptionRadarVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30)
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.GantryFilter = "1";
        }

        viewModel.Result = _repository.List(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry: viewModel.GantryFilter
        );

        InitDropDowns(viewModel);

        return !viewModel.IsPostBack
            ? View(viewModel)
            : PartialView("PartialViews/_List", viewModel);
    }
    
}
