using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Travel : BaseModel
{
    public int TravelNo { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid TrainID { get; set; } //foreign key
    public Train Train { get; set; } //nav
    public IEnumerable<TravelDetail> TravelDetails { get; set; } //nav
    public IEnumerable<Ticket> Tickets { get; set; } //nav

    public Travel() : base()
    {
        Train = new Train();
        TravelDetails = new List<TravelDetail>();
        Tickets = new List<Ticket>();
    }
    public Travel(int travelNo, DateTime startDate, DateTime endDate)
    {
        TravelNo = travelNo;
        StartDate = startDate;
        EndDate = endDate;
    }
}
