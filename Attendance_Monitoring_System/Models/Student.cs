using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; } = "";

        [Required]
        public string StudentNo { get; set; } = "";
    }
}
