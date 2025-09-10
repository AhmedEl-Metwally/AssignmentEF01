using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class AirlinePhone
    {
        [Key]
        public int AirlinePhoneId { get; set; }
        [Required,MaxLength(15)]
        public int Phone { get; set; }

        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
    }
}
