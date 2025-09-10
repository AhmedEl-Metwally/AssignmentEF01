using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class Aircraft
    {
        [Key]
        public int AircraftId { get; set; }
        public int Capacity { get; set; }
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Maj_pilot { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Assistant { get; set; } = string.Empty;
        public string Hast1 { get; set; } = string.Empty;
        public string Hast2 { get; set; } = string.Empty;


        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        public Airline Airline  { get; set; }
        public ICollection<AircraftRoute> AircraftRoutes { get; set; } = new List<AircraftRoute>();
    }
}
