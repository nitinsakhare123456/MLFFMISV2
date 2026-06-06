using DataAndModels.AppData;
using DataAndModels.DataModels.TrafficCountSummary.VM;
using DataAndModels.DataRepository.TrafficCountSummary;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.TrafficCountSummary.Controllers;

[Area("TrafficCountSummary")]
//[AllowAnonymous]
[SessionAuthorize("Admin")]
public class TrafficCountRFIDController : Controller
{
    private readonly TrafficCountSummaryRFIDRepository _repository;

    public TrafficCountRFIDController(TrafficCountSummaryRFIDRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(TrafficCountSummaryRFIDVM viewModel)
    {
        viewModel.LaneDropDown = BasicDataItems.LaneList();
    }

    public IActionResult List(TrafficCountSummaryRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30);
            viewModel.ToDateFilter = DateTime.Now;
        }

        viewModel.Result = _repository.List(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                lane_id: viewModel.LaneIDFilter);

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }
    public IActionResult Index()
    {
        return View();
    }
}

