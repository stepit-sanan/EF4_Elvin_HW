using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Driver : BaseModel
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public IEnumerable<Train> Trains { get; set; } //nav

    public Driver() : base()
    {
        Trains = new List<Train>();
    }
    public Driver(string name, string surname)
    {
        Name = name;
        Surname = surname;
    }
}
