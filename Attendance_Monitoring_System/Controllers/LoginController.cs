using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.Data;
using System.Linq;

namespace AttendanceSystem.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // Login Page
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            // Check if Admin (Teacher)
            var admin = _context.Admins.FirstOrDefault(a => a.Username == username && a.Password == password);

            if (admin != null)
            {
                // ✅ Store admin session
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("Username", admin.Username);

                return RedirectToAction("Dashboard", "Home");
            }

            // Check if Student
            var student = _context.Students.FirstOrDefault(s => s.StudentNo == username && s.StudentName == password);

            if (student != null)
            {
                // ✅ Store student session
                HttpContext.Session.SetString("Role", "Student");
                HttpContext.Session.SetString("StudentName", student.StudentName);

                return RedirectToAction("StudentDashboard", "Home");
            }

            ViewBag.Error = "Invalid username or password!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
