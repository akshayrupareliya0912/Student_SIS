using System.ComponentModel.DataAnnotations;

namespace Student_SIS.Models
{
    public class Course
    {

            [Key]
            public int Id { get; set; }

            [Required, StringLength(100)]
            public string Name { get; set; }

            // Navigation
            public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        
    }
}