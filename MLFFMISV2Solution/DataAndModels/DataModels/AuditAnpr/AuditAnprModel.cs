using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.AuditAnpr
{
    public class AuditAnprModel
    {
        public long InceptionId { get; set; }
        public string Gantry { get; set; }
        public string GantryName { get; set; }
        public DateTime EntryDt { get; set; }
        public string EventUniqueId { get; set; }
        public DateTime EventDt { get; set; }
        public string LaneId { get; set; }
        public string CchClass { get; set; }
        public string RssiValue { get; set; }
        public string FrontVehNO { get; set; }
        public string RearVehNo { get; set; }
        public string AxleCount { get; set; }
        public string FrontCamImg { get; set; }
        public string RearCamImg { get; set; }
        public string FrontCamPlateImg { get; set; }
        public string RearCamPlateImg { get; set; }
        public string ImgLocation { get; set; }
        public string EventPolicyId { get; set; }
        public string EventPolicyMsg { get; set; }
        public int ReadingCount { get; set; }
        public bool IsRejected { get; set; }
        public bool IsReady { get; set; }
        public string NewStatus { get; set; }
        public string NewVehNo { get; set; }
        public string RejectReason { get; set; }
        public bool IsSelected { get; set; }
    }
}
