using ITI.Contexts;
using ITI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI.Services
{
    internal class StudentService
    {
        private readonly ITIDbContext _context;

        public StudentService(ITIDbContext context)
        {
            _context = context;
        }

        // Create
        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        // Read all
        public List<Student> GetAllStudents()
        {
            return _context.Students
                           .Include(s => s.DepartmentStudent)
                           .Include(s => s.Stud_Courses)
                           .ToList();
        }

        // Read one by ID
        public Student? GetStudentById(int id)
        {
            return _context.Students
                           .Include(s => s.DepartmentStudent)
                           .Include(s => s.Stud_Courses)
                           .FirstOrDefault(s => s.ID == id);
        }

        // Update
        public void UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }

        // Delete
        public void DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}
