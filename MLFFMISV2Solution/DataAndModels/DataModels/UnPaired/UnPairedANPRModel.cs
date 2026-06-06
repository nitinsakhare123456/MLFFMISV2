using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.UnPaired;
public class UnPairedANPRModel
{
    public long PostincpId { get; set; }
    public string Gantry { get; set; }
    public long InceptionId { get; set; }
    public DateTime EntryDt { get; set; }
    public string EventUniqueId { get; set; }
    public DateTime EventDt { get; set; }
    public string CchClass { get; set; }
    public string VehicleClass { get; set; }
    public string LaneId { get; set; }
    public string? FrontCamImg { get; set; }
    public string? FrontCamPlateImg { get; set; }
    public string? FrontVehNo { get; set; }
    public DateTime? FrontTimestamp { get; set; }

    public string? RearCamImg { get; set; }
    public string? RearCamPlateImg { get; set; }
    public string? RearVehNo { get; set; }
    public DateTime? RearTimestamp { get; set; }
    public string? AxleCount { get; set; }
    public bool? IsDiffVehNo { get; set; }
    public bool IsRejected { get; set; }
    public string? RejectedReason { get; set; }
    public bool? IsReqtagDone { get; set; }
    public bool? IsReady { get; set; }
    public bool? IsPaired { get; set; }
    public DateTime? PairedDt { get; set; }
}