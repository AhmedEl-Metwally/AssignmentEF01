using System.ComponentModel.DataAnnotations;

namespace AirLine.Models
{
    public class Route
    {
        [Key]   
        public int RouteId { get; set; }
        public int Distance { get; set; }
        [Required, MaxLength(100)]
        public string Destination { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Origin { get; set; } = string.Empty;
        public string Classification { get; set; } = string.Empty;

        public  ICollection<AircraftRoute> AircraftRoutes { get; set; }= new List<AircraftRoute>();
    }
}
