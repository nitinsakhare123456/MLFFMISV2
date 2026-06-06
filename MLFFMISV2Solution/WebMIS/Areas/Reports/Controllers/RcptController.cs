using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.Reports.VM;
using DataAndModels.DataRepository.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace WebMIS.Areas.Reports.Controllers;

[Area("Reports")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class RcptController : Controller
{
    private readonly ReportsRepository _repository;

    public RcptController(ReportsRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(ReportsVM viewModel)
    {
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
    }

    public IActionResult LivePostIncpANPRData(ReportsVM viewModel)
    {
        viewModel.Table = _repository.LivePostIncpANPRData();
        DataTable dt = viewModel.Table;
        viewModel.PostIncpId = dt.Rows[0]["postincp_id"].ToString();
        viewModel.Gantry = dt.Rows[0]["gantry_dir"].ToString();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("PartialViews/_LivePostIncpANPRData", viewModel);
        }
        return View(viewModel);
    }


    public IActionResult LivePostIncpANPRDataDetails(string postincpId, string gantry)
    {
        var viewModel = new ReportsVM();
        {
            viewModel.Table = _repository.LivePostIncpANPRDataDetails(postincpId, gantry);

        };
        return PartialView("PartialViews/_LivePostIncpANPRDataDetails", viewModel);




    }

    public IActionResult DataValidationList(ReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            //viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30);
            viewModel.ToDateFilter = DateTime.Now;


        }

        viewModel.Table = _repository.DataValidationList(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter
                );

        //InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

    

    public IActionResult ConsolidatedSummary(ReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = (DateTime.Now.ToString("dd-MMM-yyyy") + " 00:00:00").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
            viewModel.GantryFilter = "1";
        }

        viewModel.Table = _repository.ConsolidatedSummary(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter);

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_Summary", viewModel);
    }
    public IActionResult ANPRAccuracySummaryByVRNAndClass(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.ANPRAccuracySummaryByVRNAndClass(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ANPRAccuracySummaryByVRNAndClass", viewModel);
    }
}
