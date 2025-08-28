using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Course_Inst
    {
        public int Ins_ID { get; set; }
        public Instructor Instructors { get; set; } = null!;

        public int Crs_ID { get; set; }
        public Course Courses { get; set; } = null!;


        //public int Course_ID { get; set; }
        [Range(1, 10)]
        public int Evaluate  { get; set; }
    }
}
