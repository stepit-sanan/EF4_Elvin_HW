using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Train : BaseModel
{
    public string? Code { get; set; }
    public int StandartSeat { get; set; }
    public int BusinessSeat { get; set; }
    public int VIPSeat { get; set; }
    public Guid DriverID { get; set; } //foreign key
    public Driver Driver { get; set; } //nav
    public IEnumerable<Travel> Travels { get; set; } //nav

    public Train() : base()
    {
        Driver = new Driver();
        Travels = new List<Travel>();
    }
    public Train(string code, int sSeat, int bSeat, int vSeat, Guid driverId)
    {
        Code = code;
        StandartSeat = sSeat;
        BusinessSeat = bSeat;
        VIPSeat = vSeat;
        DriverID = driverId;
    }
}
