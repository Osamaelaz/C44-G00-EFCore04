using ITI.Contexts;
using ITI.DataSeeding;
using ITI.Models;
using ITI.Services;
using Microsoft.EntityFrameworkCore;

namespace ITI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIDbContext dbContext = new ITIDbContext();
            //var Flag = ITIDBContextSeed.SeedData(dbContext);
            //if (Flag) Console.WriteLine($"Done");
            //else Console.WriteLine($"Not Completed");

            #region CRUD-Operations

            // Initialize services
            var studentService = new StudentService(dbContext);
            var courseService = new CourseService(dbContext);
            var deptService = new DepartmentService(dbContext);
            var instructorService = new InstructorService(dbContext);
            var topicService = new TopicService(dbContext);
            var studCourseService = new StudCourseService(dbContext);
            var courseInstService = new CourseInstService(dbContext);

            #region Student CRUD
            // Create
            studentService.AddStudent(new Student { ID = 10, FName = "Yara", LName = "Ibrahim", Age = 22, Dept_Id = 1 });

            // Read
            var students = studentService.GetAllStudents();
            Console.WriteLine("Students:");
            foreach (var s in students)
                Console.WriteLine($"{s.ID} - {s.FName} {s.LName}");

            // Update
            var student = studentService.GetStudentById(10);
            if (student != null)
            {
                student.Address = "Cairo";
                studentService.UpdateStudent(student);
            }

            // Delete
            studentService.DeleteStudent(10);
            #endregion

            #region Course CRUD
            // Create
            courseService.AddCourse(new Course { ID = 200, Name = "Networks", Duration = 40, Top_ID = 1 });

            // Read
            var courses = courseService.GetAllCourses();
            Console.WriteLine("Courses:");
            foreach (var c in courses)
                Console.WriteLine($"{c.ID} - {c.Name}");

            // Update
            var course = courseService.GetCourseById(200);
            if (course != null)
            {
                course.Description = "Networking basics";
                courseService.UpdateCourse(course);
            }

            // Delete
            courseService.DeleteCourse(200);
            #endregion

            #region Department CRUD
            // Create
            deptService.AddDepartment(new Department { ID = 5, Name = "Cyber Security", HiringDate = DateOnly.FromDateTime(DateTime.Now) });

            // Read
            var depts = deptService.GetAllDepartments();
            Console.WriteLine("Departments:");
            foreach (var d in depts)
                Console.WriteLine($"{d.ID} - {d.Name}");

            // Update
            var dept = deptService.GetDepartmentById(5);
            if (dept != null)
            {
                dept.Name = "Security Engineering";
                deptService.UpdateDepartment(dept);
            }

            // Delete
            deptService.DeleteDepartment(5);
            #endregion

            #region Instructor CRUD
            // Create
            instructorService.AddInstructor(new Instructor { ID = 100, Name = "Dr. Samir", Salary = 15000, Dept_Id = 1 });

            // Read
            var insts = instructorService.GetAllInstructors();
            Console.WriteLine("Instructors:");
            foreach (var i in insts)
                Console.WriteLine($"{i.ID} - {i.Name}");

            // Update
            var inst = instructorService.GetInstructorById(100);
            if (inst != null)
            {
                inst.Salary = 16000;
                instructorService.UpdateInstructor(inst);
            }

            // Delete
            instructorService.DeleteInstructor(100);
            #endregion

            #region Topic CRUD
            // Create
            topicService.AddTopic(new Topic { ID = 50, Name = "Cloud Computing" });

            // Read
            var topics = topicService.GetAllTopics();
            Console.WriteLine("Topics:");
            foreach (var t in topics)
                Console.WriteLine($"{t.ID} - {t.Name}");

            // Update
            var topic = topicService.GetTopicById(50);
            if (topic != null)
            {
                topic.Name = "Cloud & DevOps";
                topicService.UpdateTopic(topic);
            }

            // Delete
            topicService.DeleteTopic(50);
            #endregion

            #region Stud_Course CRUD
            // Create
            studCourseService.AddStudCourse(new Stud_Course { Stud_ID = 1, Course_ID = 101, Grade = 95 });

            // Read
            var studCourses = studCourseService.GetAllStudCourses();
            Console.WriteLine("Stud_Courses:");
            foreach (var sc in studCourses)
                Console.WriteLine($"Stud {sc.Stud_ID} - Course {sc.Course_ID} - Grade {sc.Grade}");

            // Update
            var scUpdate = studCourseService.GetStudCourse(1, 101);
            if (scUpdate != null)
            {
                scUpdate.Grade = 99;
                studCourseService.UpdateStudCourse(scUpdate);
            }

            // Delete
            studCourseService.DeleteStudCourse(1, 101);
            #endregion

            #region Course_Inst CRUD
            // Create
            courseInstService.AddCourseInst(new Course_Inst { Ins_ID = 2, Crs_ID = 101, Evaluate = 9 });

            // Read
            var courseInsts = courseInstService.GetAllCourseInsts();
            Console.WriteLine("Course_Insts:");
            foreach (var ci in courseInsts)
                Console.WriteLine($"Ins {ci.Ins_ID} - Crs {ci.Crs_ID} - Eval {ci.Evaluate}");

            // Update
            var ciUpdate = courseInstService.GetCourseInst(2, 101);
            if (ciUpdate != null)
            {
                ciUpdate.Evaluate = 10;
                courseInstService.UpdateCourseInst(ciUpdate);
            }

            // Delete
            courseInstService.DeleteCourseInst(2, 101);
            #endregion
            #endregion

        }
    }
}
