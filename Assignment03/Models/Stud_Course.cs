using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment03.Models
{
    public class Stud_Course
    {
        [Key, Column(Order = 0)]
        public int stud_ID { get; set; }

        [Key, Column(Order = 1)]
        public int Course_ID { get; set; }

        public decimal Grade { get; set; }

        [ForeignKey("stud_ID")]
        public virtual Student Student { get; set; }

        [ForeignKey("Course_ID")]
        public virtual Course Course { get; set; }
    }
}