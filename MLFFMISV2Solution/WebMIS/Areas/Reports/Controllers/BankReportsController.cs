using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.Reports.Controllers;

[Area("Reports")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class BankReportsController : Controller
{
    private readonly BankReportsRepository _repository;

    public BankReportsController(BankReportsRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(BankReportsVM viewModel)
    {
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
    }

    public IActionResult RequestPay(BankReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate();
            viewModel.ToDateFilter = DateTime.Now.AddDays(1).ToString("dd-MMM-yyyy 00:00:00").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.RequestPay(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        //viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_RequestPay", viewModel);
    }

    public IActionResult RevenueReport(BankReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_RevenueReport", viewModel);
            viewModel.FromDateFilter = DateTime.Parse(DateTime.Now.ToString("01-MMM-2026"));
            viewModel.ToDateFilter = DateTime.Parse(viewModel.FromDateFilter.AddMonths(1).ToString("dd-MMM-yyyy"));
        }
        else
        {
            viewModel.FromDateFilter = DateTime.Parse("01-" + viewModel.MonthFilter + "-" + viewModel.YearFilter);
            viewModel.ToDateFilter = DateTime.Parse(viewModel.FromDateFilter.AddMonths(1).ToString("dd-MMM-yyyy"));
        }

        viewModel.DataTable = _repository.RevenueReport(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        //viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_RevenueReport", viewModel);
    }
    public IActionResult ReconciliationSummary(BankReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate();
            viewModel.ToDateFilter = DateTime.Now.AddDays(1).ToString("dd-MMM-yyyy 00:00:00").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.ReconciliationSummary(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        //viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ReconciliationSummary", viewModel);
    }
    public IActionResult ConsolidatedReport(BankReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate();
            viewModel.ToDateFilter = DateTime.Now.AddDays(1).ToString("dd-MMM-yyyy 00:00:00").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.ConsolidatedReport(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        //viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ConsolidatedReport", viewModel);
    }
    public IActionResult ReconciliationDetails(BankReportsVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.ReconciliationDetails(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        //viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ReconciliationDetails", viewModel);
    }
}
