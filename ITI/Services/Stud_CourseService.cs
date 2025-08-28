using ITI.Contexts;
using ITI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI.Services
{
    internal class StudCourseService
    {
        private readonly ITIDbContext _dbContext;

        public StudCourseService(ITIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddStudCourse(Stud_Course sc)
        {
            // 1️⃣ Check if already exists
            var exists = _dbContext.stud_Courses
                .Any(x => x.Stud_ID == sc.Stud_ID && x.Course_ID == sc.Course_ID);

            if (exists)
            {
                Console.WriteLine($"Stud_Course ({sc.Stud_ID}, {sc.Course_ID}) already exists.");
                return;
            }

            // 2️⃣ Make sure navigation properties are not re-attached
            sc.Students = null!;
            sc.Courses = null!;

            // 3️⃣ Add clean entity
            _dbContext.stud_Courses.Add(sc);
            _dbContext.SaveChanges();

            Console.WriteLine($"Added Stud_Course: Student {sc.Stud_ID}, Course {sc.Course_ID}, Grade {sc.Grade}");
        }

        // READ
        public IEnumerable<Stud_Course> GetAllStudCourses()
        {
            return _dbContext.stud_Courses
                .AsNoTracking()
                .Include(sc => sc.Students)
                .Include(sc => sc.Courses)
                .ToList();
        }

        public Stud_Course? GetStudCourse(int studId, int courseId)
        {
            return _dbContext.stud_Courses
                .Include(sc => sc.Students)
                .Include(sc => sc.Courses)
                .FirstOrDefault(sc => sc.Stud_ID == studId && sc.Course_ID == courseId);
        }

        // UPDATE
        public void UpdateStudCourse(Stud_Course sc)
        {
            var existing = _dbContext.stud_Courses
                .FirstOrDefault(x => x.Stud_ID == sc.Stud_ID && x.Course_ID == sc.Course_ID);

            if (existing != null)
            {
                _dbContext.Entry(existing).CurrentValues.SetValues(sc);
                _dbContext.SaveChanges();
            }
        }

        // DELETE
        public void DeleteStudCourse(int studId, int courseId)
        {
            var sc = _dbContext.stud_Courses
                .FirstOrDefault(x => x.Stud_ID == studId && x.Course_ID == courseId);

            if (sc != null)
            {
                _dbContext.stud_Courses.Remove(sc);
                _dbContext.SaveChanges();
            }
        }
    }
}
