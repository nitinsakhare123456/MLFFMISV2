using DataAndModels;
using DataAndModels.AppData;
using DataAndModels.DataModels.Dashboard.VM;
using DataAndModels.DataModels.Vedio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebMIS.Areas.AppIntro.Controllers;

[Area("AppIntro")]
[Authorize(Roles = "ADMIN")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class DashboardController : Controller
{
    public void InitDropDowns(DashboardVM viewModel)
    {
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }
    public IActionResult Index(DashboardVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Parse(DateTime.Now.ToString("dd-MMM-yyyy"));
            viewModel.ToDateFilter = viewModel.FromDateFilter.AddDays(1);
            viewModel.GantryDirFilter = "";
        }
        var con = new SqlConnection();
        con.ConnectionString = Info.DbConnection;
        var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "[n_z_rept].[sp_dashboard_2]";
        cmd.Parameters.AddWithValue("@from_dt", viewModel.FromDateFilter);
        cmd.Parameters.AddWithValue("@to_dt", viewModel.ToDateFilter);
        if (viewModel.GantryDirFilter != "") { cmd.Parameters.AddWithValue("@gantry_dir", viewModel.GantryDirFilter); }
        if (viewModel.GantryTypeFilter != "") { cmd.Parameters.AddWithValue("@gantry_type", viewModel.GantryTypeFilter); }
        var adp = new SqlDataAdapter(cmd);
        var dataset = new DataSet();
        adp.Fill(dataset);

        InitDropDowns(viewModel);
        viewModel.SummaryDS = dataset;
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_index", viewModel);
    }

    public IActionResult Index2(DashboardVM viewModel)
    {
        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now
                 .ToString("dd-MMM-yyyy").ToDate();

            viewModel.ToDateFilter = DateTime.Now
                .ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            
        }
        var con = new SqlConnection();
        con.ConnectionString = Info.DbConnection;
        var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "[n_rept].[sp_dashboard_2]";
        cmd.Parameters.AddWithValue("@from_dt", viewModel.FromDateFilter);
        cmd.Parameters.AddWithValue("@to_dt", viewModel.ToDateFilter);
        var adp = new SqlDataAdapter(cmd);
        var dataset = new DataSet();
        adp.Fill(dataset);
       
        viewModel.SummaryDS = dataset;
        //viewModel.SummaryTable = dataset.Tables[0];
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_index2", viewModel);
        //return View(viewModel);
    }

    //public IActionResult Vedio()
    //{
    //    // Example from database
    //    //List<VideoModel> videos = _context.VideoMasters
    //    //    .Select(x => new VideoModel
    //    //    {
    //    //        Id = x.Id,
    //    //        VideoUrl = x.VideoUrl
    //    //    }).ToList();
    //    List<VedioModel> vedios = new List<VedioModel>();
    //    vedios.Add(new VedioModel { Id = "1", VedioUrl = "https://media.w3.org/2010/05/sintel/trailer.mp4" });
    //    vedios.Add(new VedioModel { Id = "2", VedioUrl = "https://interactive-examples.mdn.mozilla.net/media/cc0-videos/flower.mp4" });
    //    vedios.Add(new VedioModel { Id = "3", VedioUrl = "https://www.w3schools.com/html/mov_bbb.mp4" });
    //    return View(vedios);
    //    //return View();
    //}

}
