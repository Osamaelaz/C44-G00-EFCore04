using ITI.Contexts;
using ITI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI.Services
{
    internal class CourseInstService
    {
        private readonly ITIDbContext _dbContext;

        public CourseInstService(ITIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CREATE
        public void AddCourseInst(Course_Inst ci)
        {
            // 1️⃣ Check if already exists
            var exists = _dbContext.Course_Insts
                .Any(x => x.Ins_ID == ci.Ins_ID && x.Crs_ID == ci.Crs_ID);

            if (exists)
            {
                Console.WriteLine($"⚠️ Course_Inst ({ci.Ins_ID}, {ci.Crs_ID}) already exists.");
                return;
            }

            // 2️⃣ Prevent re-attaching navigation properties
            ci.Instructors = null!;
            ci.Courses = null!;

            // 3️⃣ Add clean entity
            _dbContext.Course_Insts.Add(ci);
            _dbContext.SaveChanges();

            Console.WriteLine($"✅ Added Course_Inst: Instructor {ci.Ins_ID}, Course {ci.Crs_ID}, Evaluate {ci.Evaluate}");
        }

        // READ ALL
        public IEnumerable<Course_Inst> GetAllCourseInsts()
        {
            return _dbContext.Course_Insts
                .AsNoTracking()
                .Include(ci => ci.Instructors)
                .Include(ci => ci.Courses)
                .ToList();
        }

        // READ ONE
        public Course_Inst? GetCourseInst(int insId, int crsId)
        {
            return _dbContext.Course_Insts
                .Include(ci => ci.Instructors)
                .Include(ci => ci.Courses)
                .FirstOrDefault(ci => ci.Ins_ID == insId && ci.Crs_ID == crsId);
        }

        // UPDATE
        public void UpdateCourseInst(Course_Inst ci)
        {
            var existing = _dbContext.Course_Insts
                .FirstOrDefault(x => x.Ins_ID == ci.Ins_ID && x.Crs_ID == ci.Crs_ID);

            if (existing != null)
            {
                _dbContext.Entry(existing).CurrentValues.SetValues(ci);
                _dbContext.SaveChanges();
                Console.WriteLine($"✅ Updated Course_Inst ({ci.Ins_ID}, {ci.Crs_ID})");
            }
        }

        // DELETE
        public void DeleteCourseInst(int insId, int crsId)
        {
            var ci = _dbContext.Course_Insts
                .FirstOrDefault(x => x.Ins_ID == insId && x.Crs_ID == crsId);

            if (ci != null)
            {
                _dbContext.Course_Insts.Remove(ci);
                _dbContext.SaveChanges();
                Console.WriteLine($"🗑️ Deleted Course_Inst ({insId}, {crsId})");
            }
        }
    }
}
