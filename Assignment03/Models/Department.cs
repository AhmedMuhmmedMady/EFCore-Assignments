using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment03.Models
{
    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        public int? Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }

        [ForeignKey("Ins_ID")]
        public virtual Instructor? Manager { get; set; }

        public virtual List<Student> Students { get; set; }
        public virtual List<Instructor> Instructors { get; set; }
    }
}
