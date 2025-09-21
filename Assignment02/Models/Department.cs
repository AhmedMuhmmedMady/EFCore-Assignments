using System;
using System.Collections.Generic;

namespace Assignment02.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime HiringDate { get; set; }

        // Foreign Key (Manager)
        public int Ins_ID { get; set; }

        // Navigation Properties
        public Instructor Manager { get; set; }
        public List<Student> Students { get; set; }
        public List<Instructor> Instructors { get; set; }
    }
}
