using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Course
    {
        public int ID { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Duration Must Be More 0")]
        public int Duration { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public int Top_ID { get; set; }
        public Topic CourseTopic { get; set; } = null!;

        public ICollection<Stud_Course> Stud_Courses = new HashSet<Stud_Course>();
        public ICollection<Course_Inst> Course_Insts = new HashSet<Course_Inst>();

    }
}
