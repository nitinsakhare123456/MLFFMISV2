using DataAndModels.AppData;
using DataAndModels.DataModels.AuditAnpr.VM;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeelabhMVCTools.MVCServices;

namespace WebMIS.Areas.Audit.Controllers;
[Area("AuditMIS")]
[Authorize(Roles = "ADMIN, Auditor")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class AuditReportsController :  MvcController<AuditAnprVM>
{
    private readonly AuditReportsRepository _repository;

    public AuditReportsController(AuditReportsRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(AuditAnprVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }

    public IActionResult AuditReportNonTollableList(AuditAnprVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-7).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.FolderList = _repository.AuditReportNonTollableList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditReportNonTollableList", viewModel);
    }

    public IActionResult AuditReportANPRSummary(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.AuditReportANPRSummary(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditReportANPRSummary", viewModel);
    }

    public IActionResult AuditReportANPRSummaryDetails(PostInceptionANPRVM viewModel)
    {
        viewModel.Folder = _repository.AuditReportANPRSummaryDetails(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            anpr_audit_status: viewModel.AuditStatusFilter);

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return PartialView("PartialViews/_AuditReportANPRSummaryDetails", viewModel);
    }

    public IActionResult AuditReportOverViewSummary(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.ToString("dd-MMM-yyyy 00:00:00").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.AuditReportOverViewSummary(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_AuditReportOverViewSummary", viewModel);
    }

    public IActionResult PlateTemperedReport(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.PlateTemperedReportDetails(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_PlateTemperedReport", viewModel);
    }

    public IActionResult ENoticeRegistered(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.DataTable = _repository.ENoticeRegistered(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter);

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ENoticeRegistered", viewModel);
    }
    public IActionResult ENoticeUnRegistered(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.ENoticeUnRegistered(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter);

        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_ENoticeUnRegistered", viewModel);
    }


    public IActionResult PlazaDataSummary(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30)
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
            viewModel.GantryFilter = "1";
        }

        viewModel.DataTable = _repository.PlazaDataSummary(
                 from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter);


        viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_PlazaDataSummary", viewModel);
    }
    public IActionResult PlazaMLFFCompareSummary(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30)
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
            viewModel.GantryFilter = "1";
        }

        viewModel.DataTable = _repository.PlazaMLFFCompareSummary(
                 from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter);


        viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_PlazaMLFFCompareSummary", viewModel);
    }

    public IActionResult UVReport(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.UVReportDetails(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter
        );

        viewModel.GantryDropDown = BasicDataItems.GantryList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_UVReport", viewModel);
    }
    protected override AuditAnprVM PrepareModelList(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }

    protected override ResultInfo DecryptModelData(AuditAnprVM viewModel)
    {
        throw new NotImplementedException();
    }
}
