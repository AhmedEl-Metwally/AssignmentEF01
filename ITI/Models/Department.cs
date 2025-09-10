using System.ComponentModel.DataAnnotations;

namespace ITI.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [MinLength(20), Required]
        public string Name { get; set; } = string.Empty;
        public int HiringDate { get; set; }
        public int InstructorId { get; set; }


        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
}
