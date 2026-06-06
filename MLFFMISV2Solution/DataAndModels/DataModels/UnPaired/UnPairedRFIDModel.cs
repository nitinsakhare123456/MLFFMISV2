using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.UnPaired;
public class UnPairedRFIDModel
{
    public long PostincpId { get; set; }
    public string Gantry { get; set; }
    public long InceptionId { get; set; }
    public DateTime EntryDt { get; set; }
    public string EventUniqueId { get; set; }
    public DateTime EventDt { get; set; }

    public string LaneId { get; set; }
    public string TagId { get; set; }
    public string Antenna { get; set; }
    public string TagClass { get; set; }
    public string CchClass { get; set; }
    public string RssiValue { get; set; }
    public int ReadingCount { get; set; }
    public bool IsRejected { get; set; }

    public string RejectedReason { get; set; }
    public bool IsReady { get; set; }
    public bool IsPaired { get; set; }

    public DateTime PairedDt { get; set; }
    public DateTime ReqtagDoneOn { get; set; }

    public string ReqtagMsgId { get; set; }
    public string? ReqtagVehNo { get; set; }
    public string ReqtagErrCode { get; set; }
}

