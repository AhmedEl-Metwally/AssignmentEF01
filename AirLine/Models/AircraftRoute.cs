using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class AircraftRoute
    {
        [Key]
        public int AircraftRouteId { get; set; }
        [ForeignKey("Aircraft")]
        public int AircraftId { get; set; }
        [ForeignKey("Route")]
        public int RouteId { get; set; }
        public DateTime Departure { get; set; }
        public int NumOfPass { get; set; }
        public int Price { get; set; }
        public DateTime Arrival { get; set; }


        public Aircraft Aircraft { get; set; }
        public Route  Route { get; set; }
    }
}
