using System.ComponentModel.DataAnnotations;

namespace AirLine.Models
{
    public class Airline
    {
        [Key]
        public int AirlineId { get; set; }
        [Required,MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [ MaxLength(250)]
        public string Address { get; set; } = string.Empty;
        public string ContPerson { get; set; } = string.Empty;


        public ICollection<Aircraft> Aircraft { get; set; } = new List<Aircraft>();
        public ICollection<AirlinePhone> AirlinePhones  { get; set; } = new List<AirlinePhone>();
        public ICollection<Employee> Employees   { get; set; } = new List<Employee>();
        public ICollection<Transaction> Transactions    { get; set; } = new List<Transaction>();
    }
}
