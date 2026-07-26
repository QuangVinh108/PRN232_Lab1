using System;
using System.Collections.Generic;
using System.Linq;
using PRN232.Lab1.StudentService.Entities;

namespace PRN232.Lab1.StudentService.Data
{
    public static class StudentDbInitializer
    {
        public static void Initialize(StudentDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization warning: {ex.Message}");
            }

            if (!context.Students.Any())
            {
                var students = new List<Student>();
                for (int i = 1; i <= 50; i++)
                {
                    students.Add(new Student
                    {
                        StudentCode = $"SE{10000 + i}",
                        FullName = $"Student FullName {i}",
                        Email = $"student{i}@fpt.edu.vn",
                        DateOfBirth = new DateTime(2000, 1, 1).AddDays(i * 15)
                    });
                }
                context.Students.AddRange(students);
                context.SaveChanges();
            }
        }
    }
}
