using DataAndModels.AppData;
using DataAndModels.DataModels.PostIncpMissing.VM;
using DataAndModels.DataRepository.PostIncpMissing;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.DailyCollection.Controllers;
[Area("DailyCollectionMIS")]
//[AllowAnonymous]
[SessionAuthorize("Admin")]
public class DailyCollectionSummaryController : Controller
{
    private readonly PostIncpMissingRFIDRepository _repository;

    public DailyCollectionSummaryController(PostIncpMissingRFIDRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(PostIncpMissingRFIDVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }
    public IActionResult List(PostIncpMissingRFIDVM viewModel)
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
                lane_id: viewModel.LaneIDFilter);


        InitDropDowns(viewModel);

        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

}
