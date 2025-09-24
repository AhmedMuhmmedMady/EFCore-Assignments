using DBContext;
using Assignment03.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new ITIDbContext();

            var dep = new Department();
            dep.Name = "IT";
            dep.HiringDate = DateTime.Now;
            context.Departments.Add(dep);
            context.SaveChanges();

            var instructor = new Instructor();
            instructor.Name = "Mostafa";
            instructor.Salary = 5000;
            instructor.Address = "Cairo";
            instructor.HourRate = 100;
            instructor.Bonus = 500;
            instructor.Department = dep;
            context.Instructors.Add(instructor);
            context.SaveChanges();

            dep.Manager = instructor;
            context.SaveChanges();

            var student = new Student();
            student.FName = "Omar";
            student.LName = "Ali";
            student.Age = 22;
            student.Address = "Cairo";
            student.Department = dep;
            context.Students.Add(student);
            context.SaveChanges();
            Console.WriteLine("Student Inserted");

            var students = context.Students.Include(s => s.Department).ToList();
            foreach (var s in students)
            {
                Console.WriteLine(s.FName + " " + s.LName + " - " + s.Department.Name);
            }

            var firstStudent = context.Students.FirstOrDefault();
            if (firstStudent != null)
            {
                firstStudent.Address = "Giza";
                context.SaveChanges();
                Console.WriteLine("Student Updated");
            }

            //var deleteStudent = context.Students.FirstOrDefault();
            //if (deleteStudent != null)
            //{
            //    context.Students.Remove(deleteStudent);
            //    context.SaveChanges();
            //    Console.WriteLine("Student Deleted");
            //}

            //var oneStudent = context.Students.FirstOrDefault();
            //if (oneStudent != null)
            //{
            //    Console.WriteLine("Lazy loading -> " + oneStudent.Department.Name);
            //}
        }
    }
}
