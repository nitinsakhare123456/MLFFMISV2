using DataAndModels.AppData;
using DataAndModels.DataModels.Inception.VM;
using DataAndModels.DataModels.PairedData;
using DataAndModels.DataRepository.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeelabhMVCTools.MVCServices;

namespace WebMIS.Areas.AuditMIS.Controllers;

[Area("AuditMIS")]
[Authorize(Roles = "ADMIN, Auditor")]
//[AllowAnonymous]
//[SessionAuthorize("Admin")]
public class AuditRFIDController : MvcController
{
    private readonly AuditRfidRepository _repository;

    public AuditRFIDController(AuditRfidRepository repository)
    {
       _repository = repository;
    }

    public void InitDropDowns(PostInceptionRFIDVM viewModel)
    {
        viewModel.GantryDropDown = BasicDataItems.GantryList();
        viewModel.LaneDropDown = BasicDataItems.LaneList();
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        viewModel.TagStatusDropDown = BasicDataItems.TagStatusList();
        viewModel.GantryDirDropDown = BasicDataItems.GantryDirList();
        viewModel.GantryTypeDropDown = BasicDataItems.GantryTypeList();
    }

    public IActionResult List(PostInceptionRFIDVM viewModel)
    {

        if (!viewModel.IsPostBack)
        {
            viewModel.FromDateFilter = DateTime.Now.AddMinutes(-60).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
            viewModel.ToDateFilter = DateTime.Now.AddMinutes(-20).ToString("dd-MMM-yyyy HH:mm:ss").ToDate();
        }
        viewModel.Folder = _repository.List(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            tag_status: viewModel.TagStatusFilter
        );

        InitDropDowns(viewModel);

        ModelState.Clear();
        return !viewModel.IsPostBack ? View(viewModel) : PartialView("PartialViews/_List", viewModel);
    }

    [HttpGet]
    public IActionResult ViewRecord(PostInceptionRFIDVM viewModel)
    {
        viewModel.File = _repository.GetDetails(viewModel.PostInceptionId);
        if (viewModel.File == null) return JsonError(MSG_RecordMoved);
        viewModel.CCHClassDropDown = BasicDataItems.CCHClassList();
        return PartialView("PartialViews/_AuditRfid", viewModel);
    }

    [HttpPost]
    public IActionResult Update(PostInceptionRFIDVM viewModel)
    {
        viewModel.AnprData.PostIncpId = viewModel.PostInceptionId.ToLong();
        viewModel.AnprData.AuditBy = User.Identity.Name.ToString();
        var rInfo = _repository.UpdateRFID(viewModel.AnprData);
        if (rInfo.HasError) return JsonError(rInfo.Message);


        InitDropDowns(viewModel);
        viewModel.Folder = _repository.List(
            from_dt: viewModel.FromDateFilter,
            to_dt: viewModel.ToDateFilter,
            gantry_dir: viewModel.GantryDirFilter,
            gantry_type: viewModel.GantryTypeFilter,
            tag_status: viewModel.TagStatusFilter
        );
        return PartialView("PartialViews/_List", viewModel);
    }


    [HttpPost]
    public string UploadFrontImg(PairRfidModel model)
    {
        string fileUrl = "";
        //--- upload file
        if (model.front_cam_url != null)
        {
            string Ext = Path.GetExtension(model.front_cam_url.FileName).ToLower();
            if (Ext != ".jpg" && Ext != ".jpeg" && Ext != ".png")
            {
                return fileUrl;
            }
            if (model.front_cam_url.Length > 5 * 1024 * 1024)
            {
                return fileUrl;
            }
            string valContentType = model.front_cam_url.ContentType;
            if (valContentType.ToLower() != "image/jpeg" && valContentType.ToLower() != "image/jpg" && valContentType.ToLower() != "image/png")
            {  
                return fileUrl;
            }
            string dirName = @"E:\MLFF\Audit_Imgs\" + DateTime.Now.ToString("yyMM") + "\\" + DateTime.Now.ToString("dd");
            if (!Directory.Exists(dirName)) { Directory.CreateDirectory(dirName); }

            string fileName = "F" + Guid.NewGuid().ToString() + Ext;
            string savePath = Path.Combine(dirName, fileName);
            //string savePath = Path.Combine(Directory.GetCurrentDirectory() + "/wwwroot/uploads/front_img", doc);
            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                model.front_cam_url.CopyTo(stream);
            }
            fileUrl = savePath;
        }
        return fileUrl;
    }

    [HttpPost]
    public string UploadBackImg(PairRfidModel model)
    {
        string fileUrl = "";
        //--- upload file
        if (model.back_cam_url != null)
        {
            string Ext = Path.GetExtension(model.back_cam_url.FileName).ToLower();
            if (Ext != ".jpg" && Ext != ".jpeg" && Ext != ".png")
            {

                return fileUrl;
            }
            if (model.back_cam_url.Length > 5 * 1024 * 1024)
            {
                return fileUrl;
            }
            string valContentType = model.back_cam_url.ContentType;
            if (valContentType.ToLower() != "image/jpeg" && valContentType.ToLower() != "image/jpg" && valContentType.ToLower() != "image/png")
            {
                return fileUrl;
            }

            using (var reader = new StreamReader(model.back_cam_url.OpenReadStream()))
            {
                var text = reader.ReadToEnd();
                if (text.ToLower().Contains("javascript"))
                {
                    //return fileUrl;
                    return "Error: File contain some malicious contents";
                }
            }

            string dirName = @"E:\MLFF\Audit_Imgs\" + DateTime.Now.ToString("yyMM") + "\\" + DateTime.Now.ToString("dd");
            if (!Directory.Exists(dirName)) { Directory.CreateDirectory(dirName); }

            string fileName = "R" + Guid.NewGuid().ToString() + Ext;
            string savePath = Path.Combine(dirName, fileName);
            //string savePath = Path.Combine(Directory.GetCurrentDirectory() + "/wwwroot/uploads/back_img", doc);
            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                model.back_cam_url.CopyTo(stream);
            }
            fileUrl = savePath;
        }
        return fileUrl;
    }
}
