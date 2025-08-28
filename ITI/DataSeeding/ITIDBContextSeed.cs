using ITI.Contexts;
using ITI.Models;
using System.Text.Json;

namespace ITI.DataSeeding
{
    internal static class ITIDBContextSeed
    {
        public static bool SeedData(ITIDbContext dbContext)
        {
            try
            {
                // 1️⃣ Topics
                if (!dbContext.topics.Any())
                {
                    var topicData = File.ReadAllText("Files\\topics.json");
                    var topics = JsonSerializer.Deserialize<List<Topic>>(topicData);
                    if (topics?.Count > 0)
                        dbContext.topics.AddRange(topics);
                    dbContext.SaveChanges();
                }

                // 2️⃣ Courses
                if (!dbContext.Courses.Any())
                {
                    var courseData = File.ReadAllText("Files\\courses.json");
                    var courses = JsonSerializer.Deserialize<List<Course>>(courseData);
                    if (courses?.Count > 0)
                        dbContext.Courses.AddRange(courses);
                    dbContext.SaveChanges();
                }

                // 3️⃣ Departments (insert first with Ins_Id = null to break cycle)
                if (!dbContext.Departments.Any())
                {
                    var deptData = File.ReadAllText("Files\\departments.json");
                    var departments = JsonSerializer.Deserialize<List<Department>>(deptData);
                    if (departments?.Count > 0)
                    {
                        foreach (var dept in departments)
                        {
                            var managerId = dept.Ins_Id; 
                            dept.Ins_Id = null;          
                            dbContext.Departments.Add(dept);
                        }
                        dbContext.SaveChanges();
                    }
                }

                // 4️⃣ Instructors (now their Dept_Id is valid)
                if (!dbContext.Instructors.Any())
                {
                    var instData = File.ReadAllText("Files\\instructors.json");
                    var instructors = JsonSerializer.Deserialize<List<Instructor>>(instData);
                    if (instructors?.Count > 0)
                        dbContext.Instructors.AddRange(instructors);
                    dbContext.SaveChanges();
                }

                // 5️⃣ Update Departments with Manager IDs (after instructors exist)
                var deptDataAgain = File.ReadAllText("Files\\departments.json");
                var departmentsWithManagers = JsonSerializer.Deserialize<List<Department>>(deptDataAgain);
                if (departmentsWithManagers != null)
                {
                    foreach (var dept in departmentsWithManagers)
                    {
                        var dbDept = dbContext.Departments.FirstOrDefault(d => d.ID == dept.ID);
                        if (dbDept != null && dept.Ins_Id.HasValue)
                        {
                            dbDept.Ins_Id = dept.Ins_Id;
                        }
                    }
                    dbContext.SaveChanges();
                }

                // 6️⃣ Students
                if (!dbContext.Students.Any())
                {
                    var studData = File.ReadAllText("Files\\students.json");
                    var students = JsonSerializer.Deserialize<List<Student>>(studData);
                    if (students?.Count > 0)
                        dbContext.Students.AddRange(students);
                    dbContext.SaveChanges();
                }

                #region stud_crs
                //// 7️⃣ Stud_Courses
                //if (!dbContext.stud_Courses.Any())
                //{
                //    var studCrsData = File.ReadAllText("Files\\stud_courses.json");
                //    var studCourses = JsonSerializer.Deserialize<List<Stud_Course>>(studCrsData);
                //    if (studCourses?.Count > 0)
                //        dbContext.stud_Courses.AddRange(studCourses);
                //    dbContext.SaveChanges();
                //} 
                #endregion
                if (!dbContext.stud_Courses.Any())
                {
                    var studCrsData = File.ReadAllText("Files\\stud_courses.json");
                    var studCourses = JsonSerializer.Deserialize<List<Stud_Course>>(studCrsData);
                    if (studCourses?.Count > 0)
                    {
                        foreach (var sc in studCourses)
                        {
                            if (!dbContext.stud_Courses.Any(x => x.Stud_ID == sc.Stud_ID && x.Course_ID == sc.Course_ID))
                            {
                                dbContext.stud_Courses.Add(sc);
                            }
                        }
                        dbContext.SaveChanges();
                    }
                }



                // 8️⃣ Course_Instructors
                if (!dbContext.Course_Insts.Any())
                {
                    var crsInstData = File.ReadAllText("Files\\course_insts.json");
                    var courseInsts = JsonSerializer.Deserialize<List<Course_Inst>>(crsInstData);
                    if (courseInsts?.Count > 0)
                        dbContext.Course_Insts.AddRange(courseInsts);
                    dbContext.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Seeding failed: {ex.Message}");
                return false;
            }
        }

    }
}
