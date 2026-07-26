using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab1.CourseService.RequestModels
{
    public class CourseRequest
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string CourseName { get; set; } = null!;

        [Required(ErrorMessage = "Semester ID is required")]
        public int SemesterId { get; set; }
    }

    public class CourseQueryParameters
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string? Fields { get; set; }
        public string? Expand { get; set; }
    }

    public class EnrollmentRequest
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Course ID is required")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Enroll date is required")]
        public DateTime EnrollDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
        public string Status { get; set; } = null!;
    }

    public class EnrollmentQueryParameters
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string? Fields { get; set; }
        public string? Expand { get; set; }
    }

    public class SemesterRequest
    {
        [Required(ErrorMessage = "Semester name is required")]
        [StringLength(100, ErrorMessage = "Semester name cannot exceed 100 characters")]
        public string SemesterName { get; set; } = null!;

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }
    }

    public class SemesterQueryParameters
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string? Fields { get; set; }
        public string? Expand { get; set; }
    }

    public class SubjectRequest
    {
        [Required(ErrorMessage = "Subject code is required")]
        [StringLength(20, ErrorMessage = "Subject code cannot exceed 20 characters")]
        public string SubjectCode { get; set; } = null!;

        [Required(ErrorMessage = "Subject name is required")]
        [StringLength(100, ErrorMessage = "Subject name cannot exceed 100 characters")]
        public string SubjectName { get; set; } = null!;

        [Required(ErrorMessage = "Credit is required")]
        [Range(1, 10, ErrorMessage = "Credit must be between 1 and 10")]
        public int Credit { get; set; }
    }

    public class SubjectQueryParameters
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string? Fields { get; set; }
        public string? Expand { get; set; }
    }
}
