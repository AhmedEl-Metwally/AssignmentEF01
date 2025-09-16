using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Position { get; set; } = string.Empty;
        public int BD_Year { get; set; }
        public int BD_Month { get; set; }
        public int BD_Day { get; set; }

        public int DepartmentId { get; set; }


        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
        public ICollection<EmployeeQualification> EmployeeQualifications { get; set; } = new List<EmployeeQualification>();

    }
}
