using FlightsData_API.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightsData_API.Data
{
    public class FlightsDbContext: DbContext
    {
        public FlightsDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Flight> Flights { get; set; }
    }
}
