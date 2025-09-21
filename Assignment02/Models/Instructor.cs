using System.Collections.Generic;

namespace Assignment02.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public decimal HourRate { get; set; }
        public decimal Bonus { get; set; }

        // Foreign Key
        public int Dept_ID { get; set; }

        // Navigation Properties
        public Department Department { get; set; }
        public List<Course_Inst> Course_Insts { get; set; }
    }
}
