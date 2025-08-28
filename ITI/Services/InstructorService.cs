using ITI.Contexts;
using ITI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI.Services
{
    public class InstructorService
    {
        private readonly ITIDbContext _context;

        public InstructorService(ITIDbContext context)
        {
            _context = context;
        }

        public void AddInstructor(Instructor instructor)
        {
            _context.Instructors.Add(instructor);
            _context.SaveChanges();
        }

        public List<Instructor> GetAllInstructors()
        {
            return _context.Instructors.Include(i => i.DepartmentInstructor)
                                       .Include(i => i.Course_Insts)
                                       .ToList();
        }

        public Instructor? GetInstructorById(int id)
        {
            return _context.Instructors.Include(i => i.DepartmentInstructor)
                                       .Include(i => i.Course_Insts)
                                       .FirstOrDefault(i => i.ID == id);
        }

        public void UpdateInstructor(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            _context.SaveChanges();
        }

        public void DeleteInstructor(int id)
        {
            var inst = _context.Instructors.Find(id);
            if (inst != null)
            {
                _context.Instructors.Remove(inst);
                _context.SaveChanges();
            }
        }
    }
}
