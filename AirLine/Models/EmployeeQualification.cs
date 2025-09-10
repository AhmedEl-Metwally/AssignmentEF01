using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Models
{
    public class EmployeeQualification
    {
        [Key]
        public int EmployeeQualificationId { get; set; }
        public string Qualification { get; set; } = string.Empty;


        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }


    }
}
