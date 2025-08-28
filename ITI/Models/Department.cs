using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly HiringDate { get; set; }
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

        public int? Ins_Id { get; set; }
        public Instructor? Manager { get; set; } = null!;
    }
}
