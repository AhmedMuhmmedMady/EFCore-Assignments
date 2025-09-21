using DBContext;

namespace Assignment02
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            using (var context = new ITIDbContext())
            {
                context.Database.EnsureCreated();
                Console.WriteLine("Database is created successfully!");
            }
        }
    }
}
