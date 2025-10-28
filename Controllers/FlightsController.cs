using FlightsData_API.Models;
using FlightsData_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightsData_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public ActionResult<List<Flight>> GetAllFlights()
        {
            return Ok(_flightService.GetAllFlights());
        }

        [HttpGet("{id}")]
        public ActionResult<List<Flight>> GetFlightById(int id)
        {
            var result = _flightService.GetFlightById(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public ActionResult<Flight> CreateFlight(Flight flight)
        {
            return Ok(_flightService.CreateFlight(flight));
        }

        [HttpPut("{id}")]
        public ActionResult<Flight> UpdateFlight(int id, Flight newFlight)
        {
            var result = _flightService.UpdateFlight(id, newFlight);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public ActionResult<string> DeleteFlight(int id)
        {
            var result = _flightService.DeleteFlight(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
