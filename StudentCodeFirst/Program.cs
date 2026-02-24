using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentCodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {

            using (var db = new SchoolContext())
            {
                Student student = new Student
                {
                    Name = "Ali Ahmed",
                    EnrollmentDate = DateTime.Now
                };

                db.Students.Add(student);
                db.SaveChanges();

                Console.WriteLine("Student added successfully!");

                var savedStudent = db.Students.FirstOrDefault();
                Console.WriteLine($"Name: {savedStudent.Name}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
