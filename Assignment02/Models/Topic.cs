using System.Collections.Generic;

namespace Assignment02.Models
{
    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; }

        // Navigation
        public List<Course> Courses { get; set; }
    }
}
