using EfCore1stApp.Data;
using EfCore1stApp.Enetites;
using Microsoft.AspNetCore.Mvc;
using Student = EfCore1stApp.Enetites.Student;

namespace EfCore1stApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Student> students = _context.Students
                .Select(s => new Student { Id = s.Id, Name = s.Name })
                .ToList();
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            Student student = new Student();
            return View(student);
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(new EfCore1stApp.Data.Student { Id = student.Id, Name = student.Name });
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dbStudent = _context.Students.Find(id);
            if (dbStudent == null)
            {
                return NotFound();
            }

            Student student = new Student
            {
                Id = dbStudent.Id,
                Name = dbStudent.Name
            };

            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var dbStudent = _context.Students.Find(student.Id);
                if (dbStudent == null)
                {
                    return NotFound();
                }
                dbStudent.Name = student.Name;
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            Student studentDetails = new Student
            {
                Id = student.Id,
                Name = student.Name
            };
            return View(studentDetails);
        }
    }
}
