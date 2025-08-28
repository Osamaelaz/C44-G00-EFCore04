using ITI.Contexts;
using ITI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI.Services
{
    public class DepartmentService
    {
        private readonly ITIDbContext _context;

        public DepartmentService(ITIDbContext context)
        {
            _context = context;
        }

        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public List<Department> GetAllDepartments()
        {
            return _context.Departments.Include(d => d.Students)
                                       .Include(d => d.Instructors)
                                       .ToList();
        }

        public Department? GetDepartmentById(int id)
        {
            return _context.Departments.Include(d => d.Students)
                                       .Include(d => d.Instructors)
                                       .FirstOrDefault(d => d.ID == id);
        }

        public void UpdateDepartment(Department department)
        {
            _context.Departments.Update(department);
            _context.SaveChanges();
        }

        public void DeleteDepartment(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
                _context.SaveChanges();
            }
        }
    }
}
