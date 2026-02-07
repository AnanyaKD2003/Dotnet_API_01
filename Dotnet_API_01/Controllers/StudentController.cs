using Dotnet_API_01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet_API_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private static List<Student> _students = new()
        {
            new Student { StudentId = 1, Name = "Ananya", Section = "A", Marks = 85 },
            new Student { StudentId = 2, Name = "Rahul", Section = "B", Marks = 78 }
        };

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(_students);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound("No student found with the above Id");

            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.StudentId = _students.Any()
                ? _students.Max(s => s.StudentId) + 1
                : 1;

            _students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.StudentId },
                student
            );
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound("Student not found");

            student.Name = updatedStudent.Name;
            student.Section = updatedStudent.Section;
            student.Marks = updatedStudent.Marks;

            return Ok(student);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound("Student not found");

            _students.Remove(student);
            return Ok();
        }
    }
}
