using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAnnotations
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string FName { get; set; }

        [Required, MaxLength(50)]
        public string LName { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public int Age { get; set; }

        public int Dep_Id { get; set; }
    }

    public class Course
    {
        [Key]
        public int ID { get; set; }

        public int Duration { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        public int Top_ID { get; set; }
    }

    public class Topic
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }
    }

    public class Course_Inst
    {
        [Key, Column(Order = 0)]
        public int inst_ID { get; set; }

        [Key, Column(Order = 1)]
        public int Course_ID { get; set; }

        [MaxLength(20)]
        public string Evaluate { get; set; }
    }

    public class Stud_Course
    {
        [Key, Column(Order = 0)]
        public int stud_ID { get; set; }

        [Key, Column(Order = 1)]
        public int Course_ID { get; set; }

        public decimal Grade { get; set; }
    }

    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        public int Ins_ID { get; set; }

        public DateTime HiringDate { get; set; }
    }

    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        public decimal Salary { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public decimal HourRate { get; set; }

        public decimal Bonus { get; set; }

        public int Dept_ID { get; set; }
    }

}