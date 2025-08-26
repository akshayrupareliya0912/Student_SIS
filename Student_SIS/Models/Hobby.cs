using System.ComponentModel.DataAnnotations;

namespace Student_SIS.Models
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        // Navigation
        public ICollection<StudentHobby> StudentHobbies { get; set; } = new List<StudentHobby>();
    }
}
