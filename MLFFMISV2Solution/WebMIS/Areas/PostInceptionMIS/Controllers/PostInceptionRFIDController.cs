using ClosedXML.Excel;
using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataRepository.PostInception;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.PostInceptionMIS.Controllers;

[Area("PostInceptionMIS")]
[Authorize(Roles = "ADMIN, Auditor")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class PostInceptionRFIDController : Controller
{
    private readonly PostInceptionRFIDRepository _repository;

    public PostInceptionRFIDController(PostInceptionRFIDRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(PostInceptionRFIDVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        viewModel.VehRegisteredDropDown = BasicDataItems.VehRegisteredList();
        viewModel.TagStatusDropDown = BasicDataItems.TagStatusList();
        viewModel.BlacklistStatusDropDown = BasicDataItems.BlacklistStatusList();
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }

    public IActionResult Summary(PostInceptionRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.Result = _repository.SummaryList(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry_dir: viewModel.GantryDirFilter,
                gantry_type: viewModel.GantryTypeFilter,
                tag_reg_status: viewModel.VehRegisteredFilter,
                tag_status: viewModel.TagStatusFilter,
                is_blacklist: viewModel.BlacklistStatusFilter);

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_Summary", viewModel);
    }

    public IActionResult ClassWiseList(PostInceptionRFIDVM viewModel)
    {
        viewModel.Folder = _repository.List(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            tag_class: viewModel.CCHClassFilter,
            tag_reg_status: viewModel.VehRegisteredFilter,
            tag_status: viewModel.TagStatusFilter,
            is_blacklist: viewModel.BlacklistStatusFilter
        );

        InitDropDowns(viewModel);
        return PartialView("PartialViews/_List", viewModel);
    }

    public IActionResult Details(PostInceptionRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.RfidList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            tag_id: viewModel.TagIDFilter,
            veh_no: viewModel.VehNoFilter,
            cch_class: viewModel.CCHClassFilter
        );

        InitDropDowns(viewModel);
        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_Details", viewModel);
    }

    public IActionResult RFIDNotProcessedList(PostInceptionRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }
        viewModel.Folder = _repository.RFIDNotProcessedList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            tag_reg_status: viewModel.VehRegisteredFilter,
            tag_status: viewModel.TagStatusFilter,
            is_blacklist: viewModel.BlacklistStatusFilter
        );

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_RFIDNotProcessedList", viewModel);
    }



    [HttpPost]
    public IActionResult ExportExcelList(PostInceptionRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            //viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15);
            viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        //viewModel.Folder = _repository.RfidList(
        //        from_dt: viewModel.FromDateFilter,
        //        to_dt: viewModel.ToDateFilter,
        //        gantry: viewModel.GantryFilter,
        //        lane_id: viewModel.LaneIDFilter,
        //        tag_id: viewModel.TagIDFilter);

        InitDropDowns(viewModel);
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Post Inception RFID");
        int crntRow = 1;

        // Column Width (adjust as needed)
        worksheet.Columns().Width = 20;

        worksheet.Range("A" + crntRow + ":F" + crntRow).Merge().Value = "Post Inception RFID List"; // Adjust this value
        worksheet.Range("A" + crntRow + ":S" + (crntRow + 1)).Style.Font.Bold = true;
        worksheet.Range("A" + crntRow + ":S" + crntRow).Style.Font.FontSize = 16;
        crntRow++;


        // Main Heading
        worksheet.Cell("A" + crntRow).Value = "From Date:";
        worksheet.Cell("B" + crntRow).Value = viewModel.FromDateFilter.ToString("dd-MMM-yyyy HH:mm");
        worksheet.Cell("C" + crntRow).Value = "To Date:";
        worksheet.Cell("D" + crntRow).Value = viewModel.ToDateFilter.ToString("dd-MMM-yyyy HH:mm");
        crntRow++;

        worksheet.Cell("A" + crntRow).Value = "Gantry:";
        worksheet.Cell("B" + crntRow).Value = viewModel.GantryFilter == null ? "All" : viewModel.GantryFilter;
        worksheet.Cell("C" + crntRow).Value = "Lane Details:";
        worksheet.Cell("D" + crntRow).Value = viewModel.LaneIDFilter == null ? "All" : viewModel.LaneIDFilter;
        worksheet.Cell("E" + crntRow).Value = "Tag Id:";
        worksheet.Cell("F" + crntRow).Value = viewModel.TagIDFilter == null ? "All" : viewModel.TagIDFilter;
        worksheet.Cell("G" + crntRow).Value = "AVC Class:";
        worksheet.Cell("H" + crntRow).Value = viewModel.CCHClassFilter == null ? "All" : viewModel.CCHClassFilter;

        crntRow++;

        // Blank Row
        crntRow++;

        // Set all columns (1 to 10) width to 20
        worksheet.Column(1).Width = 15;
        worksheet.Column(2).Width = 20;
        worksheet.Column(3).Width = 20;
        worksheet.Column(4).Width = 15;
        worksheet.Column(5).Width = 15;
        worksheet.Column(6).Width = 10;

        // Table Header
        worksheet.Cell("A" + crntRow).Value = "#";
        worksheet.Cell("B" + crntRow).Value = "Date";
        worksheet.Cell("C" + crntRow).Value = "Gantry";
        worksheet.Cell("D" + crntRow).Value = "Lane";
        worksheet.Cell("E" + crntRow).Value = "AVC Class";
        worksheet.Cell("F" + crntRow).Value = "Tag ID";
        worksheet.Range("A" + crntRow + ":F" + crntRow).Style.Font.Bold = true;
        crntRow++;

        // Initialize totals


        // Table Data
        int i = 1;
        foreach (var item in viewModel.Folder)
        {
            worksheet.Cell("A" + crntRow).Value = i++;
            worksheet.Cell("B" + crntRow).Value = item.EventDt.ToString("dd-MMM-yyyy HH:mm:ss");
            worksheet.Cell("C" + crntRow).Value = BasicDataItems.GetGantryName(item.Gantry);
            worksheet.Cell("D" + crntRow).Value = BasicDataItems.GetLaneName(item.LaneId);
            worksheet.Cell("E" + crntRow).Value = BasicDataItems.GetCCHClassName(item.CchClass);
            worksheet.Cell("F" + crntRow).Value = item.TagId;
            crntRow++;

        }

        // Add Totals Row
        byte[] fileBytes = null;
        using (var memoryStream = new MemoryStream())
        {
            workbook.SaveAs(memoryStream);
            fileBytes = memoryStream.ToArray();  // Convert the stream to a byte array
        }


        string file = "PostInception RFID_" + viewModel.FromDateFilter.ToString("dd-MMM-yyyy") + "_" + viewModel.ToDateFilter.ToString("dd-MMM-yyyy") + ".xlsx";

        // Return the file as a downloadable Excel file
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file);
    }

    public IActionResult ActualRFIDList(PostInceptionRFIDVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15);
            viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        viewModel.Folder = _repository.ActualRFIDList(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                lane_id: viewModel.LaneIDFilter,
                tag_id: viewModel.TagIDFilter);

        InitDropDowns(viewModel);

        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

    
}
