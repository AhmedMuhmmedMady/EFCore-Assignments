using System.Collections.Generic;

namespace Assignment02.Models
{
    public class Student
    {
        public int ID { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }

        // Foreign Key
        public int Dep_Id { get; set; }

        // Navigation Property
        public Department Department { get; set; }
        public List<Stud_Course> Stud_Courses { get; set; }
    }
}
