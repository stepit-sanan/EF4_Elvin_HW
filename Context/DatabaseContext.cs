using EF4_Elvin_HW.Models.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EF4_Elvin_HW.Context;

public class DatabaseContext : DbContext
{
    public DbSet<City> Cities { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Passenger> Passengers { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Train> Trains { get; set; }
    public DbSet<Travel> Travels { get; set; }
    public DbSet<TravelDetail> TravelDetails { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=LAPTOP-ARLQAJSU;Initial Catalog=EF4ElvinHW;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
    }
}
