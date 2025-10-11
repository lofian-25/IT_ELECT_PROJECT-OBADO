using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }

        // 🧾 Show registration form
        public IActionResult Index()
        {
            return View();
        }

        // 🧾 Process registration form
        [HttpPost]
        public IActionResult Index(string role, string username, string password, string studentName, string studentNo)
        {
            if (role == "Admin")
            {
                // Create admin (teacher)
                var admin = new Admin
                {
                    Username = username,
                    Password = password
                };
                _context.Admins.Add(admin);
                _context.SaveChanges();

                ViewBag.Message = "Admin registered successfully!";
            }
            else if (role == "Student")
            {
                // Create student
                var student = new Student
                {
                    StudentName = studentName,
                    StudentNo = studentNo
                };
                _context.Students.Add(student);
                _context.SaveChanges();

                ViewBag.Message = "Student registered successfully!";
            }
            else
            {
                ViewBag.Message = "Please select a valid role.";
            }

            return View();
        }
    }
}
