using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.PostInceptionMissing
{
    public class PostIncpMissingANPRModel
    {
        public long InceptionId { get; set; }
        public long PostincpId { get; set; }
        
        public string Gantry { get; set; }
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
       
    }
}
