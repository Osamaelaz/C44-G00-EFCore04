using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Stud_Course
    {
        public int Stud_ID { get; set; }
        public Student Students { get; set; } = null!;
        public int Course_ID { get; set; }
        public Course Courses { get; set; } = null!;

        [Range(0,100)]
        public int Grade { get; set; }
    }
}
