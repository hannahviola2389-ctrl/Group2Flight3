using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Group2Flight.Models;

namespace Group2Flight.Areas.Airlines.Controllers
{
    [Area("Airlines")]
    public class FlightsController : Controller
    {
        private FlightContext context;

        public FlightsController(FlightContext ctx)
        {
            context = ctx;
        }

        // GET: Airlines/Flights/Index
        public IActionResult Index()
        {
            var model = new FlightViewModel
            {
                Flights = context.Flights
                    .Include(f => f.Airline)
                    .ToList(),
                Airlines = context.Airlines.ToList(),
                EditingFlight = null
            };

            return View(model);
        }

        // POST: Airlines/Flights/Add
        [HttpPost]
        public IActionResult Add(
            [Bind(Prefix = "EditingFlight")] Flight flight,
            string Date,
            string DepartureTime,
            string ArrivalTime)
        {
            if (!string.IsNullOrEmpty(Date))
                flight.Date = Convert.ToDateTime(Date);

            if (!string.IsNullOrEmpty(DepartureTime))
                flight.DepartureTime = Convert.ToDateTime(DepartureTime);

            if (!string.IsNullOrEmpty(ArrivalTime))
                flight.ArrivalTime = Convert.ToDateTime(ArrivalTime);

            ModelState.Remove("Date");
            ModelState.Remove("DepartureTime");
            ModelState.Remove("ArrivalTime");
            ModelState.Remove("EditingFlight.Date");
            ModelState.Remove("EditingFlight.DepartureTime");
            ModelState.Remove("EditingFlight.ArrivalTime");

            if (flight.Date.HasValue)
            {
                if (flight.Date.Value.Date <= DateTime.Today)
                    ModelState.AddModelError("EditingFlight.Date",
                        "Date must be in the future");
                else if (flight.Date.Value.Date > DateTime.Today.AddYears(3))
                    ModelState.AddModelError("EditingFlight.Date",
                        "Date cannot be more than 3 years ahead");
            }
            else
            {
                ModelState.AddModelError("EditingFlight.Date", "Date is required");
            }

            if (TempData["RemoteValidated"] == null)
            {
                bool exists = context.Flights.Any(f =>
                    f.Date == flight.Date &&
                    f.FlightCode == flight.FlightCode);
                if (exists)
                    ModelState.AddModelError("EditingFlight.Date",
                        "Flight already exists for this date");
            }
            TempData.Remove("RemoteValidated");

            if (ModelState.IsValid)
            {
                context.Flights.Add(flight);
                context.SaveChanges();

                TempData["message"] = $"Flight {flight.FlightCode} has been added.";
                return RedirectToAction("Index");
            }

            var model = new FlightViewModel
            {
                Flights = context.Flights.Include(f => f.Airline).ToList(),
                Airlines = context.Airlines.ToList(),
                EditingFlight = null
            };

            return View("Index", model);
        }

        // GET: Airlines/Flights/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var flight = context.Flights
                .Include(f => f.Airline)
                .FirstOrDefault(f => f.FlightId == id);

            if (flight == null) return NotFound();

            var model = new FlightViewModel
            {
                Flights = context.Flights.Include(f => f.Airline).ToList(),
                Airlines = context.Airlines.ToList(),
                EditingFlight = flight
            };

            return View("Index", model);
        }

        // POST: Airlines/Flights/Edit
        [HttpPost]
        public IActionResult Edit(
            [Bind(Prefix = "EditingFlight")] Flight flight,
            string Date,
            string DepartureTime,
            string ArrivalTime)
        {
            if (!string.IsNullOrEmpty(Date))
                flight.Date = Convert.ToDateTime(Date);

            if (!string.IsNullOrEmpty(DepartureTime))
                flight.DepartureTime = Convert.ToDateTime(DepartureTime);

            if (!string.IsNullOrEmpty(ArrivalTime))
                flight.ArrivalTime = Convert.ToDateTime(ArrivalTime);

            ModelState.Remove("Date");
            ModelState.Remove("DepartureTime");
            ModelState.Remove("ArrivalTime");
            ModelState.Remove("EditingFlight.Date");
            ModelState.Remove("EditingFlight.DepartureTime");
            ModelState.Remove("EditingFlight.ArrivalTime");

            if (flight.Date.HasValue)
            {
                if (flight.Date.Value.Date <= DateTime.Today)
                    ModelState.AddModelError("EditingFlight.Date",
                        "Date must be in the future");
                else if (flight.Date.Value.Date > DateTime.Today.AddYears(3))
                    ModelState.AddModelError("EditingFlight.Date",
                        "Date cannot be more than 3 years ahead");
            }
            else
            {
                ModelState.AddModelError("EditingFlight.Date", "Date is required");
            }

            if (TempData["RemoteValidated"] == null)
            {
                bool exists = context.Flights.Any(f =>
                    f.Date == flight.Date &&
                    f.FlightCode == flight.FlightCode &&
                    f.FlightId != flight.FlightId);
                if (exists)
                    ModelState.AddModelError("EditingFlight.Date",
                        "Flight already exists for this date");
            }
            TempData.Remove("RemoteValidated");

            if (ModelState.IsValid)
            {
                context.Flights.Update(flight);
                context.SaveChanges();

                TempData["message"] = $"Flight {flight.FlightCode} has been updated.";
                return RedirectToAction("Index");
            }

            var model = new FlightViewModel
            {
                Flights = context.Flights.Include(f => f.Airline).ToList(),
                Airlines = context.Airlines.ToList(),
                EditingFlight = flight
            };

            return View("Index", model);
        }

        // POST: Airlines/Flights/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);

            if (flight != null)
            {
                context.Flights.Remove(flight);
                context.SaveChanges();

                TempData["message"] = $"Flight {flight.FlightCode} has been deleted.";
            }

            return RedirectToAction("Index");
        }
    }
}