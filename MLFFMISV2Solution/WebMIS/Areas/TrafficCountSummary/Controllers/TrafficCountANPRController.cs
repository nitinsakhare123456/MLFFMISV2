using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.TrafficCountSummary.VM;
using DataAndModels.DataRepository.Inception;
using DataAndModels.DataRepository.TrafficCountSummary;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.TrafficCountSummary.Controllers;

[Area("TrafficCountSummary")]
//[AllowAnonymous]
[SessionAuthorize("Admin")]
public class TrafficCountANPRController : Controller
    {
        private readonly TrafficCountSummaryANPRRepository _repository;

        public TrafficCountANPRController(TrafficCountSummaryANPRRepository repository)
        {
            _repository = repository;
        }

        public void InitDropDowns(TrafficCountSummaryANPRVM viewModel)
        {
            viewModel.LaneDropDown = BasicDataItems.LaneList();
        }

        public IActionResult List(TrafficCountSummaryANPRVM viewModel)   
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

