using ClosedXML.Excel;
using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.PostInceptionMissing.VM;
using DataAndModels.DataRepository.Inception;
using DataAndModels.DataRepository.PostIncpMissing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebMIS.AppCodes;

namespace WebMIS.Areas.PostIncptionMissingMIS.Controllers;

[Area("PostIncpMissingMIS")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class PostIncpMissingANPRController : Controller
{
    private readonly PostIncpMissingANPRRepository _repository;

    public PostIncpMissingANPRController(PostIncpMissingANPRRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(PostIncpMissingANPRVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
    }

    public IActionResult List(PostIncpMissingANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30);
            //viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        viewModel.Folder = _repository.List(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                lane_id: viewModel.LaneIDFilter,
                veh_no: viewModel.VehNoFilter,
                cch_class: viewModel.CCHClassFilter
                );                  
               
        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }


    [HttpPost]
    public IActionResult ExportExcelList(PostIncpMissingANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-30).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            //viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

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
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Post Inception ANPR");
        int crntRow = 1;

        // Column Width (adjust as needed)
        worksheet.Columns().Width = 20;

        worksheet.Range("A" + crntRow + ":I" + crntRow).Merge().Value = "Post Inception Missing ANPR List"; // Adjust this value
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
       
        crntRow++;

        // Blank Row
        crntRow++;

        // Set all columns (1 to 10) width to 20
        worksheet.Column(1).Width = 15;
        worksheet.Column(2).Width = 20;
        worksheet.Column(3).Width = 20;
        worksheet.Column(4).Width = 15;
        worksheet.Column(5).Width = 15;
        worksheet.Column(6).Width = 15;
        worksheet.Column(7).Width = 15;
        worksheet.Column(8).Width = 15;
        worksheet.Column(9).Width = 15;

        // Table Header
        worksheet.Cell("A" + crntRow).Value = "#";
        worksheet.Cell("B" + crntRow).Value = "Date";
        worksheet.Cell("C" + crntRow).Value = "Gantry";
        worksheet.Cell("D" + crntRow).Value = "Lane";
        worksheet.Cell("E" + crntRow).Value = "AVC Class";
        worksheet.Cell("F" + crntRow).Value = "Veh No";
        worksheet.Cell("G" + crntRow).Value = "Axle Count";
        worksheet.Cell("H" + crntRow).Value = "Front Cam Img";
        worksheet.Cell("I" + crntRow).Value = "Rear Cam Img";
        worksheet.Range("A" + crntRow + ":I" + crntRow).Style.Font.Bold = true;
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
            worksheet.Cell("F" + crntRow).Value = !string.IsNullOrWhiteSpace(item.FrontVehNO) ? item.FrontVehNO : item.RearVehNo;
            worksheet.Cell("G" + crntRow).Value = item.AxleCount;
            worksheet.Cell("H" + crntRow).Value = item.FrontCamImg;
            worksheet.Cell("I" + crntRow).Value = item.RearCamImg;
            crntRow++;

        }

        // Add Totals Row
        byte[] fileBytes = null;
        using (var memoryStream = new MemoryStream())
        {
            workbook.SaveAs(memoryStream);
            fileBytes = memoryStream.ToArray();  // Convert the stream to a byte array
        }


        string file = "PostInceptionMissing ANPR_" + viewModel.FromDateFilter.ToString("dd-MMM-yyyy") + "_" + viewModel.ToDateFilter.ToString("dd-MMM-yyyy") + ".xlsx";

        // Return the file as a downloadable Excel file
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file);
    }


}
