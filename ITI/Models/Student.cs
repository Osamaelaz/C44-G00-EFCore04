using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Student
    {
        public int ID { get; set; }
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string? Address { get; set; }
        [Range(18,60)]
        public int Age { get; set; }
        public int Dept_Id { get; set; }
        public Department DepartmentStudent { get; set; } = null!;

        public ICollection<Stud_Course> Stud_Courses = new HashSet<Stud_Course>();

    }
}
