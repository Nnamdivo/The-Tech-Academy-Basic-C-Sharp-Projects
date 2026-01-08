using System;

namespace CodeFirstConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                var student = new Student
                {
                    StudentName = "John Doe",
                    DateOfBirth = new DateTime(2000, 1, 1),
                    Height = 5.5m,
                    Weight = 150.5f
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully!");
                Console.WriteLine($"Student ID: {student.StudentID}");
                Console.WriteLine($"Student Name: {student.StudentName}");
                Console.WriteLine($"Date of Birth: {student.DateOfBirth}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

