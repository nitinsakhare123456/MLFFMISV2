using DataAndModels.AppData;
using DataAndModels.DataModels.HourlyTrafficAnpr.VM;
using DataAndModels.DataRepository.HourlyTrafficANPR;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.TrafficMIS.Controllers;

[Area("TrafficMIS")]
public class HourlyTrafficANPRController : Controller
    {
        private readonly HourlyTrafficANPRRepository _repository;

        public HourlyTrafficANPRController(HourlyTrafficANPRRepository repository)
        {
            _repository = repository;
        }

        public void InitDropDowns(HourlyTrafficANPRVM viewModel)
        {
            viewModel.LaneDropDown = BasicDataItems.LaneList();
        }

        public IActionResult List(HourlyTrafficANPRVM viewModel)   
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

