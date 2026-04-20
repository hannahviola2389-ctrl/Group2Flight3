using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Group2Flight.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z]{2}\d{1,4}$",
            ErrorMessage = "FlightCode must start with 2 letters and 1-4 digits")]
        public string FlightCode { get; set; } = "";

        [Required]
        [RegularExpression(@"^[A-Za-z ]{1,50}$",
            ErrorMessage = "From must be letters only, 50 max")]
        public string From { get; set; } = "";

        [Required]
        [RegularExpression(@"^[A-Za-z ]{1,50}$",
            ErrorMessage = "To must be letters only, 50 max")]
        public string To { get; set; } = "";

        [Required]
        [FutureDate(3)]
        [Remote("CheckFlight", "Validation",
            AdditionalFields = "EditingFlight.FlightCode,EditingFlight.FlightId",
            ErrorMessage = "Flight already exists for this date")]
        public DateTime? Date { get; set; }

        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        public string CabinType { get; set; } = "";

        [Range(0, 5000, ErrorMessage = "Emission must be >= 0 and less than 5,000 kg CO2")]
        public double Emission { get; set; }

        public string AircraftType { get; set; } = "";

        [Range(0, 50000, ErrorMessage = "Price must be >= 0 and less than 50,000")]
        public decimal Price { get; set; }

        public int AirlineId { get; set; }

        public Airline? Airline { get; set; }
    }
}