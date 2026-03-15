using Microsoft.AspNetCore.Mvc;
using StudentSystem.Data;
using System.Linq;

namespace StudentSystem.Controllers
{
    public class StudentController : Controller
    {
        AppDbContext context;

        public StudentController(AppDbContext _context)
        {
            context = _context;
        }

        public IActionResult ShowAll()
        {
            var students = context.Students.ToList();
            return View(students);
        }

        public IActionResult ShowDetails(int id)
        {
            var student = context.Students.FirstOrDefault(s => s.Id == id);
            return View(student);
        }
    }
}
