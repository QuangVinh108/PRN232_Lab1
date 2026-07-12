using System;
using System.Collections.Generic;
using System.Linq;
using PRN232.Lab1.Repositories.Entities;

namespace PRN232.Lab1.Repositories.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                // Catch database already exists error or other startup issues safely
                Console.WriteLine($"Database initialization warning: {ex.Message}");
            }

            // Check if already seeded
            if (context.Semesters.Any())
            {
                return; // DB has been seeded
            }

            // 1. Seed Semesters (at least 5 semesters)
            var semesters = new List<Semester>();
            for (int i = 1; i <= 5; i++)
            {
                semesters.Add(new Semester
                {
                    SemesterName = $"Semester {i}",
                    StartDate = DateTime.UtcNow.AddMonths(-i * 4),
                    EndDate = DateTime.UtcNow.AddMonths(-i * 4 + 4)
                });
            }
            context.Semesters.AddRange(semesters);
            context.SaveChanges();

            // 2. Seed Subjects (at least 10 subjects)
            var subjects = new List<Subject>();
            for (int i = 1; i <= 10; i++)
            {
                subjects.Add(new Subject
                {
                    SubjectCode = $"SUBJ{i:D3}",
                    SubjectName = $"Subject Name {i}",
                    Credit = 3
                });
            }
            context.Subjects.AddRange(subjects);
            context.SaveChanges();

            // 3. Seed Students (at least 50 students)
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

            // 4. Seed Courses (at least 20 courses)
            var courses = new List<Course>();
            for (int i = 1; i <= 20; i++)
            {
                // Assign each course to a semester
                var semester = semesters[(i - 1) % semesters.Count];
                courses.Add(new Course
                {
                    CourseName = $"Course Name {i}",
                    SemesterId = semester.SemesterId
                });
            }
            context.Courses.AddRange(courses);
            context.SaveChanges();

            // 5. Seed Enrollments (at least 500 enrollments)
            // With 50 students and 20 courses, we can enroll each student in 10 courses
            var enrollments = new List<Enrollment>();
            for (int sIndex = 0; sIndex < students.Count; sIndex++)
            {
                var student = students[sIndex];
                for (int cIndex = 0; cIndex < 10; cIndex++)
                {
                    var course = courses[(sIndex + cIndex) % courses.Count];
                    enrollments.Add(new Enrollment
                    {
                        StudentId = student.StudentId,
                        CourseId = course.CourseId,
                        EnrollDate = DateTime.UtcNow.AddDays(-10),
                        Status = "Active"
                    });
                }
            }
            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();

            // 6. Seed Users
            if (!context.Users.Any())
            {
                var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                var userPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                context.Users.AddRange(new List<User>
                {
                    new User { Username = "admin", PasswordHash = adminPasswordHash, Role = "Admin" },
                    new User { Username = "user", PasswordHash = userPasswordHash, Role = "User" }
                });
                context.SaveChanges();
            }
        }
    }
}
