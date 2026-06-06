namespace DataAndModels.DataModels.Inception;

public class InceptionRFIDModel
{
    public long InceptionId { get; set; }
    public string Gantry { get; set; }
    public string GantryName { get; set; }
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
    public bool IsReady { get; set; }
}
