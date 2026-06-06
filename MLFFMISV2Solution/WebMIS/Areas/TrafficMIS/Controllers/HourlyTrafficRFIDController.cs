using DataAndModels.AppData;
using DataAndModels.DataModels.HourlyTrafficRFID.VM;
using DataAndModels.DataRepository.HourlyTrafficRFID;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.TrafficMIS.Controllers;

[Area("TrafficMIS")]
public class HourlyTrafficRFIDController : Controller
    {
        private readonly HourlyTrafficRFIDRepository _repository;

        public HourlyTrafficRFIDController(HourlyTrafficRFIDRepository repository)
        {
            _repository = repository;
        }

        public void InitDropDowns(HourlyTrafficRFIDVM viewModel)
        {
            viewModel.LaneDropDown = BasicDataItems.LaneList();
        }

        public IActionResult List(HourlyTrafficRFIDVM viewModel)   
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

