namespace Assignment02.Models
{
    public class Course_Inst
    {
        // Composite Key (Instructor + Course)
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }

        public string Evaluate { get; set; }

        // Navigation
        public Instructor Instructor { get; set; }
        public Course Course { get; set; }
    }
}
