using Microsoft.AspNetCore.Mvc;
using StudentEnrollmentApi.Models;

namespace StudentEnrollmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private static List<Student> Students = new()
        {
            new Student { Id = 1, FirstName = "Mike", LastName = "Gomez", Year = 1, OldSchool = "Calayan Educational Foundation Inc.", Enrolled = true, Department = "CS", Gender = "Female", Address = "Manila" },
            new Student { Id = 2, FirstName = "Roosc", LastName = "Zano", Year = 2, OldSchool = "Marry Hill College", Enrolled = true, Department = "Tourism & Hospitality", Gender = "Male", Address = "Angeles Pampangga" },
            new Student { Id = 2, FirstName = "Linus", LastName = "Torvalds", Year = 2, OldSchool = "Sacred Heart College", Enrolled = true, Department = "Engineering", Gender = "Male", Address = "Quezon City" },
            new Student { Id = 2, FirstName = "Ron", LastName = "Cada", Year = 2, OldSchool = "Manuel S. Enverga University", Enrolled = true, Department = "CS", Gender = "Male", Address = "Taguig City" },
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(Students);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            return student == null ? NotFound() : Ok(student);
        }

        [HttpGet("search")]
        public IActionResult Search(string? gender, string? department)
        {
            var query = Students.AsQueryable();
            if (!string.IsNullOrEmpty(gender)) query = query.Where(s => s.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(department)) query = query.Where(s => s.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            student.Id = Students.Any() ? Students.Max(s => s.Id) + 1 : 1;
            Students.Add(student);
            // Returns 201 Created with Location header
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student updatedStudent)
        {
            var index = Students.FindIndex(s => s.Id == id);
            if (index == -1) return NotFound();
            
            updatedStudent.Id = id; 
            Students[index] = updatedStudent;
            return NoContent(); 
        }

        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] bool enrolledStatus)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            student.Enrolled = enrolledStatus;
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            
            Students.Remove(student);
            return NoContent(); // 204
        }

        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var stats = Students.GroupBy(s => s.Department)
                .Select(group => new
                {
                    Department = group.Key,
                    TotalStudents = group.Count(),
                    GenderDivision = group.GroupBy(s => s.Gender)
                                          .Select(g => new { Gender = g.Key, Count = g.Count() })
                });

            return Ok(stats);
        }

        [HttpGet("oldschools")]
        public IActionResult GetOldSchools()
        {
            var oldSchools = Students
                .Where(s => !string.IsNullOrWhiteSpace(s.OldSchool))
                .Select(s => s.OldSchool.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return Ok(oldSchools);
        }
    }
}