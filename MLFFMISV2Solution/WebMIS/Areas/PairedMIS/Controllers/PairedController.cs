using ClosedXML.Excel;
using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.PairedData.VM;
using DataAndModels.DataRepository.Paired;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.PairedDataMIS.Controllers;

[Area("PairedMIS")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class PairedController : Controller
{
    private readonly PairedDataRepository _repository;

    public PairedController(PairedDataRepository repository)
    {
        _repository = repository;
    }

    public void InitDropDowns(PairedDataVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }

    public IActionResult Summary(PairedDataVM viewModel)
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
                gantry_type: viewModel.GantryTypeFilter);

        InitDropDowns(viewModel);
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_Summary", viewModel);
    }

    public IActionResult ClassWiseList(PairedDataVM viewModel)
    {
        viewModel.Folder = _repository.List(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            cch_class: viewModel.CCHClassFilter
        );

        InitDropDowns(viewModel);
        return PartialView("PartialViews/_SummaryList", viewModel);
    }

    public IActionResult RFIDWithANPR(PairedDataVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.RFIDWithANPRList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            lane_id: viewModel.LaneIDFilter,
            veh_no: viewModel.VehNoFilter,
            tag_id: viewModel.TagIDFilter,
            cch_class: viewModel.CCHClassFilter
        );

        InitDropDowns(viewModel);

        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

    public IActionResult RFIDWithNoANPR(PairedDataVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.RFIDWithNoANPRList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            lane_id: viewModel.LaneIDFilter,
            veh_no: viewModel.VehNoFilter,
            tag_id: viewModel.TagIDFilter,
            cch_class: viewModel.CCHClassFilter
        );

        InitDropDowns(viewModel);
        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

    public IActionResult ANPRWithNoRFID(PairedDataVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        }

        viewModel.Folder = _repository.ANPRWithNoRFIDList(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            lane_id: viewModel.LaneIDFilter,
            tag_id:viewModel.TagIDFilter,
            veh_no: viewModel.VehNoFilter,
            cch_class: viewModel.CCHClassFilter
        );

        InitDropDowns(viewModel);
        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }






    public IActionResult List(PairedDataVM viewModel)
    {
        //if (!viewModel.IsPostBack)
        //{
        //    viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
        //    viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time
        //    viewModel.GantryFilter = "1";
        //}

        //viewModel.Folder = _repository.List(
        //        from_dt: viewModel.FromDateFilter,
        //        to_dt: viewModel.ToDateFilter,
        //        gantry: viewModel.GantryFilter,
        //        lane_id: viewModel.LaneIDFilter,
        //         veh_no: viewModel.VehNoFilter,
        //        tag_id: viewModel.TagIDFilter);

        //InitDropDowns(viewModel);

        //ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView(viewModel);
    }

    [HttpPost]
    public IActionResult ExportExcelList(PairedDataVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            //viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15);
            viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        //viewModel.Folder = _repository.List(
        //        from_dt: viewModel.FromDateFilter,
        //        to_dt: viewModel.ToDateFilter,
        //        gantry: viewModel.GantryFilter,
        //        lane_id: viewModel.LaneIDFilter,
        //        tag_id: viewModel.TagIDFilter);

        InitDropDowns(viewModel);
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Paired Data");
        int crntRow = 1;

        // Column Width (adjust as needed)
        worksheet.Columns().Width = 20;

        worksheet.Range("A" + crntRow + ":F" + crntRow).Merge().Value = "Paired Data List"; // Adjust this value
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
        worksheet.Column(6).Width = 15;
        worksheet.Column(7).Width = 15;
        worksheet.Column(8).Width = 15;
        worksheet.Column(9).Width = 15;
        worksheet.Column(10).Width = 15;

        // Table Header
        worksheet.Cell("A" + crntRow).Value = "#";
        worksheet.Cell("B" + crntRow).Value = "Date";
        worksheet.Cell("C" + crntRow).Value = "Gantry";
        worksheet.Cell("D" + crntRow).Value = "Lane";
        worksheet.Cell("E" + crntRow).Value = "AVC Class";
        worksheet.Cell("F" + crntRow).Value = "Tag ID";
        worksheet.Cell("G" + crntRow).Value = "Veh No";
        worksheet.Cell("H" + crntRow).Value = "Axle Count";
        worksheet.Cell("I" + crntRow).Value = "Front Cam Img";
        worksheet.Cell("J" + crntRow).Value = "Rear Cam Img";
        worksheet.Range("A" + crntRow + ":J" + crntRow).Style.Font.Bold = true;
        crntRow++;

        // Initialize totals


        // Table Data
        int i = 1;
        foreach (var item in viewModel.Folder)
        {
            worksheet.Cell("A" + crntRow).Value = i++;
            worksheet.Cell("B" + crntRow).Value = item.PairDt.ToString("dd-MMM-yyyy HH:mm:ss");
            worksheet.Cell("C" + crntRow).Value = BasicDataItems.GetGantryName(item.Gantry);
            worksheet.Cell("D" + crntRow).Value = BasicDataItems.GetLaneName(item.LaneId);
            worksheet.Cell("E" + crntRow).Value = BasicDataItems.GetCCHClassName(item.CchClass);
            worksheet.Cell("F" + crntRow).Value = item.TagId;
            worksheet.Cell("G" + crntRow).Value = item.VehNO;
            worksheet.Cell("H" + crntRow).Value = item.AxleCount;
            worksheet.Cell("I" + crntRow).Value = item.FrontCamImg;
            worksheet.Cell("J" + crntRow).Value = item.RearCamImg;
            crntRow++;

        }

        // Add Totals Row
        byte[] fileBytes = null;
        using (var memoryStream = new MemoryStream())
        {
            workbook.SaveAs(memoryStream);
            fileBytes = memoryStream.ToArray();  // Convert the stream to a byte array
        }


        string file = "Paired Data_" + viewModel.FromDateFilter.ToString("dd-MMM-yyyy") + "_" + viewModel.ToDateFilter.ToString("dd-MMM-yyyy") + ".xlsx";

        // Return the file as a downloadable Excel file
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file);
    }
    
    
    


    public IActionResult UnRegisteredANPR(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            // viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            //  viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15);
            viewModel.ToDateFilter = DateTime.Now;
            viewModel.GantryFilter = "1";
        }

        viewModel.Result = _repository.UnRegisteredANPR(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter);


        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_UnRegisteredANPR", viewModel);
    }
    public IActionResult UnRegisteredANPRDetails(PostInceptionANPRVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15).ToString("dd-MMM-yyyy HH:mm").ToDate(); // remove seconds from time
            viewModel.ToDateFilter = DateTime.Now.ToString("dd-MMM-yyyy HH:mm").ToDate();   // remove seconds from time

            //viewModel.FromDateFilter = DateTime.Now.AddMinutes(-15);
            //viewModel.ToDateFilter = DateTime.Now;

            viewModel.GantryFilter = "1";
        }

        viewModel.Folder = _repository.UnRegisteredANPRDetails(
                from_dt: viewModel.FromDateFilter,
                to_dt: viewModel.ToDateFilter,
                gantry: viewModel.GantryFilter,
                cch_class: viewModel.CCHClassFilter);

        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_UnRegisteredANPRDetails", viewModel);
    }


}
