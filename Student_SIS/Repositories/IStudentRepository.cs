using Student_SIS.Models;

namespace Student_SIS.Repositories
{
    public interface IStudentRepository
    {
        bool AddStudent(Student student, string selectedCourses, string selectedHobbies);
        bool UpdateStudent(Student student, string selectedCourses, string selectedHobbies);
        List<Student> GetAllStudents();
        Student GetStudentById(int id);
        bool DeleteStudent(int id);

        List<Course> GetAllCourses();
        List<Hobby> GetAllHobbies();

    }
}
