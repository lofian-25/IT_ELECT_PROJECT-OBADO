using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // 🧑‍🏫 Admin / Teacher Dashboard
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || role != "Admin")
            {
                // 🔒 If not logged in or not an Admin, redirect to Login
                return RedirectToAction("Index", "Login");
            }

            // ✅ Include related Student and Subject data
            var attendanceList = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .OrderByDescending(a => a.Date)
                .ToList();

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(attendanceList);
        }

        // 👩‍🎓 Student Dashboard
        public IActionResult StudentDashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Student")
            {
                // 🔒 Only for students
                return RedirectToAction("Index", "Login");
            }

            var studentName = HttpContext.Session.GetString("StudentName");

            // ✅ Find this student’s attendance records
            var attendanceList = _context.Attendances
                .Include(a => a.Subject)
                .Include(a => a.Student)
                .Where(a => a.Student.StudentName == studentName)
                .OrderByDescending(a => a.Date)
                .ToList();

            ViewBag.StudentName = studentName;
            return View(attendanceList);
        }

        // 🕒 Add Attendance (for teachers)
        [HttpGet]
        public IActionResult AddAttendance()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Subjects = _context.Subjects.ToList();
            return View();
        }

        // 🕒 Add Attendance (POST)
        [HttpPost]
        public IActionResult AddAttendance(Attendance model)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToAction("Index", "Login");
            }

            if (ModelState.IsValid)
            {
                model.Date = DateTime.Now.Date;
                model.TimeIn = DateTime.Now.TimeOfDay;

                _context.Attendances.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Attendance successfully recorded!";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Subjects = _context.Subjects.ToList();
            return View(model);
        }

        // 🚪 Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
