using System;
using System.Collections.Generic;
using System.Linq;
using PRN232.Lab1.CourseService.Entities;

namespace PRN232.Lab1.CourseService.Data
{
    public static class CourseDbInitializer
    {
        public static void Initialize(CourseDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization warning: {ex.Message}");
            }

            if (context.Semesters.Any())
            {
                return;
            }

            // 1. Seed Semesters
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

            // 2. Seed Subjects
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

            // 3. Seed Courses
            var courses = new List<Course>();
            for (int i = 1; i <= 20; i++)
            {
                var semester = semesters[(i - 1) % semesters.Count];
                courses.Add(new Course
                {
                    CourseName = $"Course Name {i}",
                    SemesterId = semester.SemesterId
                });
            }
            context.Courses.AddRange(courses);
            context.SaveChanges();

            // 4. Seed Enrollments
            var enrollments = new List<Enrollment>();
            for (int sId = 1; sId <= 50; sId++)
            {
                for (int cIndex = 0; cIndex < 10; cIndex++)
                {
                    var course = courses[(sId - 1 + cIndex) % courses.Count];
                    enrollments.Add(new Enrollment
                    {
                        StudentId = sId,
                        CourseId = course.CourseId,
                        EnrollDate = DateTime.UtcNow.AddDays(-10),
                        Status = "Active"
                    });
                }
            }
            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();
        }
    }
}
