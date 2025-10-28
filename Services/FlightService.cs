using FlightsData_API.Data;
using FlightsData_API.Models;

namespace FlightsData_API.Services
{
    public interface IFlightService
    {
        public List<Flight> GetAllFlights();
        public Flight? GetFlightById(int id);
        public Flight CreateFlight(Flight flight);
        public Flight UpdateFlight(int id, Flight newFlight);
        public string? DeleteFlight(int id);
    }

    public class FlightService : IFlightService
    {
        private readonly FlightsDbContext _dbContext;

        public FlightService(FlightsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Flight> GetAllFlights()
        {
            return _dbContext.Flights.ToList();
        }

        public Flight? GetFlightById(int id)
        {
            Flight flight = _dbContext.Flights.Find(id);
            return flight;
        }

        public Flight CreateFlight(Flight flight)
        {
            var newFlight = _dbContext.Flights.Add(flight);
            _dbContext.SaveChanges();
            return newFlight.Entity;
        }

        public Flight UpdateFlight(int id, Flight newFlight)
        {
            Flight flight = _dbContext.Flights.Find(id);

            if (flight == null)
            {
                return null;
            }

            _dbContext.Entry(flight).CurrentValues.SetValues(newFlight);
            _dbContext.SaveChanges();

            return flight;
        }

        public string? DeleteFlight(int id)
        {
            Flight flight = _dbContext.Flights.Find(id);

            if (flight == null)
            {
                return null;
            }

            _dbContext.Flights.Remove(flight);
            _dbContext.SaveChanges();

            return $"Flight with id: {id} successfully deleted";
        }
    }
}
