using System.ComponentModel.DataAnnotations;

namespace StudentEnrollmentApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string OldSchool { get; set; } = string.Empty;
        public bool Enrolled { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
    }
}