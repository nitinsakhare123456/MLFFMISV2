namespace DataAndModels.DataModels.PostInception;

    public class PostInceptionRFIDModel
    {
    public long InceptionId { get; set; }
    public long PostInceptionId { get; set; }
    public string Gantry { get; set; }
    public string GantryName { get; set; }
    public DateTime EntryDt { get; set; }
    public string EventUniqueId { get; set; }
    public DateTime EventDt { get; set; }
    public string LaneId { get; set; }

    public string TagId { get; set; }
    public string ReqTagVehNo { get; set; }
    public string FrontVehNO { get; set; }
    public string RearVehNo { get; set; }
    public string Antenna { get; set; }
    public string TagClass { get; set; }
    public string CchClass { get; set; }
    public string RssiValue { get; set; }
    public int ReadingCount { get; set; }
    public bool IsRejected { get; set; }
    public bool IsReady { get; set; }

    public string AxleCount { get; set; }
    public string FrontCamImg { get; set; }
    public string RearCamImg { get; set; }

    public string TagStatus { get; set; }
    
    public bool? IsBlacklist { get; set; }
}

