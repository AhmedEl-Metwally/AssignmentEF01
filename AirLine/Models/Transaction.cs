using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Date { get; set; }


        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }


    }
}
