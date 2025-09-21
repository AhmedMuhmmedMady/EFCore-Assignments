using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAnnotations
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string FName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LName { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public int Age { get; set; }

        // Relation with Department
        public int Dep_Id { get; set; }
        [ForeignKey("Dep_Id")]
        public Department Department { get; set; }

        // Relation with Stud_Course
        public List<Stud_Course> Stud_Courses { get; set; }
    }

    public class Course
    {
        [Key]
        public int ID { get; set; }

        public int Duration { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        // Relation with Topic
        public int Top_ID { get; set; }
        [ForeignKey("Top_ID")]
        public Topic Topic { get; set; }

        // Relations with students and instructors
        public List<Stud_Course> Stud_Courses { get; set; }
        public List<Course_Inst> Course_Insts { get; set; }
    }

    public class Topic
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        // Relation with Courses
        public List<Course> Courses { get; set; }
    }

    public class Course_Inst
    {
        [Key, Column(Order = 0)]
        public int inst_ID { get; set; }

        [Key, Column(Order = 1)]
        public int Course_ID { get; set; }

        [MaxLength(20)]
        public string Evaluate { get; set; }

        [ForeignKey("inst_ID")]
        public Instructor Instructor { get; set; }

        [ForeignKey("Course_ID")]
        public Course Course { get; set; }
    }

    public class Stud_Course
    {
        [Key, Column(Order = 0)]
        public int stud_ID { get; set; }

        [Key, Column(Order = 1)]
        public int Course_ID { get; set; }

        public decimal Grade { get; set; }

        [ForeignKey("stud_ID")]
        public Student Student { get; set; }

        [ForeignKey("Course_ID")]
        public Course Course { get; set; }
    }

    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public int Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }

        [ForeignKey("Ins_ID")]
        public Instructor Manager { get; set; }

        // Relations
        public List<Student> Students { get; set; }
        public List<Instructor> Instructors { get; set; }
    }

    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public decimal Salary { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public decimal HourRate { get; set; }
        public decimal Bonus { get; set; }

        // Relation with Department
        public int Dept_ID { get; set; }
        [ForeignKey("Dept_ID")]
        public Department Department { get; set; }

        // Relation with Courses
        public List<Course_Inst> Course_Insts { get; set; }
    }
}