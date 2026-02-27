using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class City : BaseModel
{
    public string Name { get; set; }
    public IEnumerable<Station> Stations { get; set; }

    public City() : base()
    {
        Stations = new List<Station>();
    }
    public City(string name)
    {
        Name = name;
    }
}
