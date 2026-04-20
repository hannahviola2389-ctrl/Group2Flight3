using Microsoft.AspNetCore.Mvc;
using Group2Flight.Models;

public class ValidationController : Controller
{
    private FlightContext context;

    public ValidationController(FlightContext ctx)
    {
        context = ctx;
    }
    public JsonResult CheckFlight(DateTime date, string flightCode, int flightId = 0)
    {
        TempData["RemoteValidated"] = true;

        var exists = context.Flights.Any(f =>
            f.Date == date &&
            f.FlightCode == flightCode &&
            f.FlightId != flightId);  // exclude current row when editing

        if (exists)
            return Json("Flight already exists for this date");

        return Json(true);
    }
}
