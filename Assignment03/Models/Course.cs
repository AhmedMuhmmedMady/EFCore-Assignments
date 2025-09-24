using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment03.Models
{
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

        [ForeignKey("Top_ID")]
        public virtual Topic Topic { get; set; }

        public virtual List<Stud_Course> Stud_Courses { get; set; }
        public virtual List<Course_Inst> Course_Insts { get; set; }
    }
}