using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [MinLength(20), Required]
        public string Name { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        [MinLength(250)]
        public string Description { get; set; } = string.Empty;
        public int TopicId { get; set; }


        public Topic Topic  { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public ICollection<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();

    }
}
