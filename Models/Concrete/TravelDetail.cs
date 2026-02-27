using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class TravelDetail : BaseModel
{
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public int KmToNextStation { get; set; }
    public Guid TravelID { get; set; } //foreign key
    public Guid StationID { get; set; } //foreign key
    public Travel Travel { get; set; } //nav
    public Station Station { get; set; } //nav

    public TravelDetail() : base()
    {
        Travel = new Travel();
        Station = new Station();
    }
    public TravelDetail(DateTime depDate, DateTime arrDate, int kmToNextStation, Guid travelId, Guid stationId)
    {
        DepartureDate = depDate;
        ArrivalDate = arrDate;
        KmToNextStation = kmToNextStation;
        TravelID = travelId;
        StationID = stationId;
    }
}
