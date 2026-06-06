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
public class LidarController : Controller
{
    private readonly InceptionLidarRepository _repository;

    public LidarController(InceptionLidarRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(InceptionLidarVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult Summary(InceptionLidarVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30)
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.GantryFilter = "1";
        }

        viewModel.Result = _repository.SummaryList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry: viewModel.GantryFilter
        );

        InitDropDowns(viewModel);

        return !viewModel.IsPostBack
            ? View(viewModel)
            : PartialView("PartialViews/_Summary", viewModel);
    }
    
}
