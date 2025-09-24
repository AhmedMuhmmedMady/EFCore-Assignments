using System.ComponentModel.DataAnnotations;

namespace Assignment03.Models
{
    public class Topic
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        public virtual List<Course> Courses { get; set; }
    }
}