using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;
using StudentPortal.Models;
using StudentPortal.Models.Entities;

namespace StudentPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel viewModel)
        {
            var student = new Student
            {
                Name = viewModel.Name,
                Email=viewModel.Email,
                PhoneNumber=viewModel.PhoneNumber,
                IsSubscribed=viewModel.IsSubscribed
            };

            await _context.Students.AddAsync(student);
            await  _context.SaveChangesAsync();

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student viewModel)
        {
            var student = await _context.Students.FindAsync(viewModel.StudentId);
            if(student is not null)
            {
                student.Name = viewModel.Name;
                student.Email = viewModel.Email;
                student.PhoneNumber = viewModel.PhoneNumber;
                student.IsSubscribed = viewModel.IsSubscribed;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Get","Student");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var students = await _context.Students.FindAsync(id);

            if(students is not null)
            {
                _context.Students.Remove(students);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Get", "Student");
        }
    }
}
