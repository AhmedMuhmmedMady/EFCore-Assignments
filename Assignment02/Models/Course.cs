using System.Collections.Generic;

namespace Assignment02.Models
{
    public class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Foreign Key
        public int Top_ID { get; set; }

        // Navigation Properties
        public Topic Topic { get; set; }
        public List<Stud_Course> Stud_Courses { get; set; }
        public List<Course_Inst> Course_Insts { get; set; }
    }
}
