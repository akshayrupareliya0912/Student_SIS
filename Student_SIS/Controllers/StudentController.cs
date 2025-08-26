using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Student_SIS.Models;
using Student_SIS.Repositories;

namespace Student_SIS.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var students = _repository.GetAllStudents();
            return View(students);
        }

        // ================================
        // Create
        // ================================
        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student, List<int> SelectedCourseIds, List<int> SelectedHobbyIds)
        {
            if (ModelState.IsValid)
            {
                string selectedCourses = SelectedCourseIds != null ? string.Join(",", SelectedCourseIds) : "";
                string selectedHobbies = SelectedHobbyIds != null ? string.Join(",", SelectedHobbyIds) : "";

                bool result = _repository.AddStudent(student, selectedCourses, selectedHobbies);

                if (result)
                {
                    // ✅ Redirect if insert succeeded
                    return RedirectToAction("Index");
                }

                // Optional: Display insert failure message
                ModelState.AddModelError("", "Failed to insert student record.");
            }

            // Ensure dropdowns are loaded again before returning view
            LoadDropdowns();

            return View(student);
        }



        // ================================
        // Edit
        // ================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _repository.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            ViewBag.SelectedCourseIds = student.StudentCourses.Select(sc => sc.CourseId).ToList();
            ViewBag.SelectedHobbyIds = student.StudentHobbies.Select(sh => sh.HobbyId).ToList();

            LoadDropdowns();
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student, List<int> SelectedCourseIds, List<int> SelectedHobbyIds)
        {
            if (ModelState.IsValid)
            {
                string selectedCourses = SelectedCourseIds != null ? string.Join(",", SelectedCourseIds) : "";
                string selectedHobbies = SelectedHobbyIds != null ? string.Join(",", SelectedHobbyIds) : "";

                bool result = _repository.UpdateStudent(student, selectedCourses, selectedHobbies);
                if (result)
                {
                    return RedirectToAction("Index");
                }
            }

            ViewBag.SelectedCourseIds = SelectedCourseIds;
            ViewBag.SelectedHobbyIds = SelectedHobbyIds;
            LoadDropdowns();
            return View(student);
        }

        // ================================
        // Details
        // ================================
        public IActionResult Details(int id)
        {
            var student = _repository.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // ================================
        // Delete
        // ================================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _repository.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            bool result = _repository.DeleteStudent(id);
            if (result)
            {
                return RedirectToAction("Index");
            }

            return View("Error");
        }


        // ================================
        // Utility Method
        // ================================
        private void LoadDropdowns()
        {
            var courses = _repository.GetAllCourses();
            var hobbies = _repository.GetAllHobbies();

            ViewBag.Courses = courses.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();

            ViewBag.Hobbies = hobbies.Select(h => new SelectListItem
            {
                Value = h.Id.ToString(),
                Text = h.Name
            }).ToList();
        }
    }
}