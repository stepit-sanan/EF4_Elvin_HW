using EF4_Elvin_HW.Models.Abstract;

namespace EF4_Elvin_HW.Models.Concrete;

public class Passenger : BaseModel
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public IEnumerable<Ticket> Tickets { get; set; } //nav

    public Passenger() : base()
    {
        Tickets = new List<Ticket>();
    }
    public Passenger(string name, string surname)
    {
        Name = name;
        Surname = surname;
    }
}
