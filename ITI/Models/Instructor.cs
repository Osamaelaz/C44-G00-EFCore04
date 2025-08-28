using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        [Range(1, double.MaxValue,ErrorMessage ="Salary Must Be Positive")]
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "HoursRateBouns Must Be >=0")]
        public decimal HoursRateBouns { get; set; }
        public int Dept_Id { get; set; }
        public Department DepartmentInstructor { get; set; } = null!;
        public Department? DepartmentManager { get; set; }
        public ICollection<Course_Inst> Course_Insts = new HashSet<Course_Inst>();

    }
}
