using ITI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Contexts
{
    public class ITIDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;Database=ITI;Trusted_Connection=true;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            #region MyRegion
            modelBuilder.Entity<Department>()
       .Property(d => d.ID)
       .ValueGeneratedNever();

            // Student
            modelBuilder.Entity<Student>()
                .Property(s => s.ID)
                .ValueGeneratedNever();

            // Course
            modelBuilder.Entity<Course>()
                .Property(c => c.ID)
                .ValueGeneratedNever();

            // Topic
            modelBuilder.Entity<Topic>()
                .Property(t => t.ID)
                .ValueGeneratedNever();

            // Instructor
            modelBuilder.Entity<Instructor>()
                .Property(i => i.ID)
                .ValueGeneratedNever();

            // Stud_Course
            modelBuilder.Entity<Stud_Course>()
                .Property(sc => sc.Stud_ID)
                .ValueGeneratedNever();
            modelBuilder.Entity<Stud_Course>()
                .Property(sc => sc.Course_ID)
                .ValueGeneratedNever();

            // Course_Inst
            modelBuilder.Entity<Course_Inst>()
                .Property(ci => ci.Ins_ID)
                .ValueGeneratedNever();
            modelBuilder.Entity<Course_Inst>()
                .Property(ci => ci.Crs_ID)
                .ValueGeneratedNever();



            #endregion
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Stud_Course> stud_Courses { get; set; }
        public DbSet<Topic> topics { get; set; }

    }
}
