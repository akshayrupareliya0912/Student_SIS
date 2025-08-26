using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Student_SIS.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required (ErrorMessage ="Name Must be Required")]
        [StringLength(20,ErrorMessage ="Name Cannot Exced 20 Character")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Father Name Must be Required")]
        [StringLength(20, ErrorMessage ="Father Name Cannot Exceed 20 Character")]
        public string FatherName { get; set; }

        [Required(ErrorMessage = "Mother Name Must be Required")]
        [StringLength(20, ErrorMessage = "Mother Name Cannot Exceed 20 Character")]
        public string MotherName { get; set; }

        [Required(ErrorMessage ="Phone Number Must be required")]
        [RegularExpression(@"^\+?[0-9]*$", ErrorMessage = "Phone number is invalid.")]
        [StringLength(10, ErrorMessage ="It Must be 10 Digits")]
        public string PhoneNumber { get; set; }

        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage ="Email is Required")]
        [StringLength(50,ErrorMessage ="It Cannot Exceed 50 Character")]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(10)]
        public string Gender { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [Required, StringLength(255)]
        public string Address { get; set; }

        [StringLength(5)]
        public string? BloodGroup { get; set; }

        [Required, StringLength(50)]
        public string Department { get; set; }

        // Navigation properties
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public ICollection<StudentHobby> StudentHobbies { get; set; } = new List<StudentHobby>();
    }
}
