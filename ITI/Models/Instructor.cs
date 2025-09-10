using System.ComponentModel.DataAnnotations;

namespace ITI.Models
{
    public class Instructor
    {
        [Key]
        public int InstructorId { get; set; }
        [MinLength(20), Required]
        public string Name { get; set; } = string.Empty;
        [MinLength(250)]
        public string Address { get; set; } = string.Empty;
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public int HourRate { get; set; }
        public int DepartmentId { get; set; }

        public Department Department  { get; set; }
        public ICollection<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();

    }
}
