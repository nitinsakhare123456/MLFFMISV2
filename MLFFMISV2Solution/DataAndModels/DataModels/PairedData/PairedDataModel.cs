namespace DataAndModels.DataModels.PairedData;

public class PairedDataModel
{
    public long PairId { get; set; }
    public string Gantry { get; set; }
    public string GantryName { get; set; }
    
    public DateTime PairDt { get; set; }
    public string PairType { get; set; }
    public DateTime RfidEventDt { get; set; }
    public DateTime ANPREventDt { get; set; }
    public string LaneId { get; set; }
    public string TagId { get; set; }
    public string AxleCount { get; set; }
    public string TagClass { get; set; }
    public string CchClass { get; set; }
    public string VehNO { get; set; }
    public string FrontCamImg { get; set; }
    public string RearCamImg { get; set; }
    public string FrontCamPlateImg { get; set; }
    public string RearCamPlateImg { get; set; }
    public string ImgLocation { get; set; }
}
