using Microsoft.Data.SqlClient;
using Student_SIS.Data;
using Student_SIS.Models;

namespace Student_SIS.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbHelper _dbHelper;
        public StudentRepository(DbHelper dbHelper)

        {
            _dbHelper = dbHelper;
        }

        public bool AddStudent(Student student, string selectedCourses, string selectedHobbies)
        {
            using (SqlConnection conn = _dbHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("InsertStudent", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", student.Name);
                    cmd.Parameters.AddWithValue("@FatherName", student.FatherName);
                    cmd.Parameters.AddWithValue("@MotherName", student.MotherName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", student.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@Gender", student.Gender);
                    cmd.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth < new DateTime(1990, 1, 1) ? DBNull.Value : student.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Address", student.Address);
                    cmd.Parameters.AddWithValue("@BloodGroup", string.IsNullOrEmpty(student.BloodGroup) ? DBNull.Value : student.BloodGroup);
                    cmd.Parameters.AddWithValue("@Department", student.Department);
                    cmd.Parameters.AddWithValue("@CourseIds", string.IsNullOrEmpty(selectedCourses) ? DBNull.Value : selectedCourses);
                    cmd.Parameters.AddWithValue("@HobbyIds", string.IsNullOrEmpty(selectedHobbies) ? DBNull.Value : selectedHobbies);

                    conn.Open();

                    try
                    {
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error: " + ex.Message);
                        return false;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
        }


        public bool DeleteStudent(int id) 
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DeleteStudent", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        public List<Student> GetAllStudents() 
        {
            List<Student> students = new List<Student>();
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("GetAllStudent", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var student = new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        FatherName = reader["FatherName"].ToString(),
                        MotherName = reader["MotherName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        Email = reader["Email"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        Address = reader["Address"].ToString(),
                        BloodGroup = reader["BloodGroup"]?.ToString(),
                        Department = reader["Department"].ToString(),
                        // Optional: store as raw string or split into collection
                        StudentCourses = reader["Courses"] != DBNull.Value
                            ? reader["Courses"].ToString().Split(',').Select(c => new StudentCourse
                            {
                                Course = new Course { Name = c.Trim() }
                            }).ToList()
                            : new List<StudentCourse>(),

                        StudentHobbies = reader["Hobbies"] != DBNull.Value
                            ? reader["Hobbies"].ToString().Split(',').Select(h => new StudentHobby
                            {
                                Hobby = new Hobby { Name = h.Trim() }
                            }).ToList()
                            : new List<StudentHobby>()
                    };

                    students.Add(student);
                }

            }
            return students;
        }

        public Student GetStudentById(int id) 
        {
            Student student = null;
            using (SqlConnection con = _dbHelper.GetConnection()) 
            {
                SqlCommand cmd= new SqlCommand("GetStudent", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student = new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        FatherName = reader["FatherName"].ToString(),
                        MotherName = reader["MotherName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        Email = reader["Email"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        Address = reader["Address"].ToString(),
                        BloodGroup = reader["BloodGroup"].ToString(),
                        Department = reader["Department"].ToString(),
                        StudentCourses = new List<StudentCourse>(),
                        StudentHobbies = new List<StudentHobby>()
                    };
                }
            }
            return student;
        }
        public bool UpdateStudent(Student student, string selectedCourses, string selectedHobbies)
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                con.Open();               
                SqlCommand cmd = new SqlCommand("UpdateStudent", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@Id", student.Id);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@FatherName", student.FatherName);
                cmd.Parameters.AddWithValue("@MotherName", student.MotherName);
                cmd.Parameters.AddWithValue("@PhoneNumber", student.PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Gender", student.Gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth < new DateTime(1753, 1, 1) ? DBNull.Value : student.DateOfBirth);
                cmd.Parameters.AddWithValue("@Address", student.Address);
                cmd.Parameters.AddWithValue("@BloodGroup", student.BloodGroup);
                cmd.Parameters.AddWithValue("@Department", student.Department);
                cmd.Parameters.AddWithValue("@Courses", selectedCourses);
                cmd.Parameters.AddWithValue("@Hobbies", selectedHobbies);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM Courses", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    courses.Add(new Course
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString()
                    });
                }
            }

            return courses;
        }

        public List<Hobby> GetAllHobbies()
        {
            List<Hobby> hobbies = new List<Hobby>();

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM Hobbies", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    hobbies.Add(new Hobby
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString()
                    });
                }
            }

            return hobbies;
        }
    }
}
