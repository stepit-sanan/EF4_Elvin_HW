using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Station : BaseModel
{
    public string Name { get; set; }
    public Guid CityID { get; set; } //foreign key
    public City City { get; set; } //nav
    public IEnumerable<TravelDetail> TravelDetails { get; set; } //nav

    public Station() : base()
    {
        City = new City();
        TravelDetails = new List<TravelDetail>();
    }
    public Station(string name, Guid cityId)
    {
        Name = name;
        CityID = cityId;
    }
}
