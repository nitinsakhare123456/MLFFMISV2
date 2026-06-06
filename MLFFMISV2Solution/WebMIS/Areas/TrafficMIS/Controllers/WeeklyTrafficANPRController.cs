using DataAndModels.AppData;
using DataAndModels.DataModels.WeeklyTrafficANPR.VM;
using DataAndModels.DataRepository.WeeklyTrafficANPR;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.TrafficMIS.Controllers;

[Area("TrafficMIS")]
public class WeeklyTrafficANPRController : Controller
    {
        private readonly WeeklyTrafficANPRRepository _repository;

        public WeeklyTrafficANPRController(WeeklyTrafficANPRRepository repository)
        {
            _repository = repository;
        }

        public void InitDropDowns(WeeklyTrafficANPRVM viewModel)
        {
            viewModel.LaneDropDown = BasicDataItems.LaneList();
        }

        public IActionResult List(WeeklyTrafficANPRVM viewModel)   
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

