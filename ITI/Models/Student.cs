using System.ComponentModel.DataAnnotations;

namespace ITI.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [MinLength(20), Required]
        public string FName { get; set; } = string.Empty;
        [MinLength(50), Required]
        public string LName { get; set; } = string.Empty;
        [Range(18,60)]
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
        public int DepartmentId { get; set; }


        public Department Department  { get; set; }
        public ICollection<StudentCourse> StudentCourses  { get; set; } = new List<StudentCourse>();
    }
}
