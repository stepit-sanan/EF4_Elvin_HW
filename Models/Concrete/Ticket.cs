using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Ticket : BaseModel
{
    public Guid PassengerID { get; set; } //foreign key
    public Guid TravelID { get; set; } //foreign key
    public Passenger Passenger { get; set; } //nav
    public Travel Travel { get; set; } //nav

    public Ticket() : base()
    {
        Passenger = new Passenger();
        Travel = new Travel();
    }
    public Ticket(Guid passendgerId, Guid travelId)
    {
        PassengerID = passendgerId;
        TravelID = travelId;
    }
}
