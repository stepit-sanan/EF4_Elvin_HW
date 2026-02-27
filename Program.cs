using EF4_Elvin_HW.Context;
using EF4_Elvin_HW.Models.Concrete;
using EF4_Elvin_HW.Repositories.Abstract;
using EF4_Elvin_HW.Repositories.Concrete;

DatabaseContext context = new DatabaseContext();
IRepository<City> cityRepo = new BaseRepository<City>(context);
IRepository<Driver> driverRepo = new BaseRepository<Driver>(context);
IRepository<Passenger> passengerRepo = new BaseRepository<Passenger>(context);
IRepository<Station> stationRepo = new BaseRepository<Station>(context);
IRepository<Ticket> ticketRepo = new BaseRepository<Ticket>(context);
IRepository<Train> trainRepo = new BaseRepository<Train>(context);
IRepository<Travel> travelRepo = new BaseRepository<Travel>(context);
IRepository<TravelDetail> travelDetailRepo = new BaseRepository<TravelDetail>(context);

//Passengers
var passenger1 = new Passenger("Sanan", "Gambarov");
var passenger2 = new Passenger("Kamran", "Piriyev");
context.SaveChanges();

//Drivers
var driver1 = new Driver("Tarlan", "Huseynzade");
var driver2 = new Driver("Hamid", "Aliyev");
context.SaveChanges();

//Trains
var train1 = new Train("t1", 100, 50, 10, driver1.ID);
var train2 = new Train("t2", 100, 50, 10, driver2.ID);
context.SaveChanges();

//Cities
var city1 = new City("Baku");
var city2 = new City("Ganja");
var city3 = new City("Qazax");
context.SaveChanges();

//Stations
var station1 = new Station("Baku 1", city1.ID);
var station2 = new Station("Baku 2", city1.ID);
var station3 = new Station("Ganja Int", city2.ID);
var station4 = new Station("Qazax Loc", city3.ID);
context.SaveChanges();

//Travels
var travel1 = new Travel(1, new DateTime(2026, 1, 1), new DateTime(2026, 1, 2));
context.SaveChanges();

//TravelDetails
var travelDetail1 = new TravelDetail(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), 150, travel1.ID, station1.ID);
var travelDetail2 = new TravelDetail(new DateTime(2026, 1, 1), new DateTime(2026, 1, 1), 200, travel1.ID, station3.ID);
var travelDetail3 = new TravelDetail(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), 100, travel1.ID, station4.ID);
context.SaveChanges();

//Tickets
var ticket1 = new Ticket(passenger1.ID, travel1.ID);
context.SaveChanges();

Console.WriteLine("Complete");













