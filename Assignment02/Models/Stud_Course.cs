namespace Assignment02.Models
{
    public class Stud_Course
    {
        // Composite Key (Student + Course)
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }

        public decimal Grade { get; set; }

        // Navigation
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
