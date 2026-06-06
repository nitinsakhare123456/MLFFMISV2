using System.Globalization;

namespace DataAndModels.DataModels.Inception;

public class PostInceptionANPRModel
{
    public long InceptionId { get; set; }
    public long PostInceptionId { get; set; }
    public string Gantry { get; set; }
    public string GantryName { get; set; }
    public DateTime EntryDt { get; set; }
    public string EventUniqueId { get; set; }
    public DateTime EventDt { get; set; }
    public string LaneId { get; set; }

    public string CchClass { get; set; }
    public string VehClass { get; set; }
    public string RssiValue { get; set; }
    public string FrontVehNO { get; set; }
    public string RearVehNo { get; set; }
    public string AxleCount { get; set; }
    public string FrontCamImg { get; set; }
    public string RearCamImg { get; set; }
    public string FrontCamPlateImg { get; set; }
    public string RearCamPlateImg { get; set; }
    public string EventPolicyId { get; set; }
    public string EventPocilyMsg { get; set; }
    public int ReadingCount { get; set; }
    public bool IsRejected { get; set; }
    public bool IsReady { get; set; }
    public string FirstCamRecording { get; set; }
    public string LastCamRecording { get; set; }
    public string ImgLocation { get; set; }
    public string AuditVehNo { get; set; }
    public string AuditVehClass { get; set; }
    public string AuditAxleCount { get; set; }
    public string AuditStatus { get; set; }
    public bool IsSelected { get; set; }
    public string IsAllowedEdit { get; set; }
    public DateTime AnprAuditDt { get; set; }
    public string AnprAuditBy { get; set; }
    public string ReqTagID { get; set; }
    public string TagStatus { get; set; }
    public bool IsPlateTempered { get; set; }
    public string FrontOverviewRecording { get; set; }
    public string RearOverviewRecording { get; set; }
    public string TotalCount { get; set; }
}
