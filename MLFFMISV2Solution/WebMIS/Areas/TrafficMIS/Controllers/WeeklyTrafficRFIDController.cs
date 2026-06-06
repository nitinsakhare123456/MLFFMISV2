using DataAndModels.AppData;
using DataAndModels.DataModels.WeeklyTrafficRFID.VM;
using DataAndModels.DataRepository.WeeklyTrafficRFID;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.TrafficMIS.Controllers;

[Area("TrafficMIS")]
public class WeeklyTrafficRFIDController : Controller
    {
        private readonly WeeklyTrafficRFIDepository _repository;

        public WeeklyTrafficRFIDController(WeeklyTrafficRFIDepository repository)
        {
            _repository = repository;
        }

        public void InitDropDowns(WeeklyTrafficRFIDVM viewModel)
        {
            viewModel.LaneDropDown = BasicDataItems.LaneList();
        }

        public IActionResult List(WeeklyTrafficRFIDVM viewModel)   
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
        
    }

