using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.PairedData;

public class PairRfidModel
{
    public long PostIncpId { get; set; }
    public string VehicleClass { get; set; }
    public string VehicleNo { get; set; }
    public string FrontCamImg { get; set; }
    public string BackCamImg { get; set; }
    public string AuditBy { get; set; }
    public int AxleCount { get; set; }
    public IFormFile? back_cam_url { get; set; }
    public IFormFile? front_cam_url { get; set; }

}
