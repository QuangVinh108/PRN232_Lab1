using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN232.Lab1.CourseService.ResponseModels
{
    public class PaginationMetadata
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PaginationMetadata? Pagination { get; set; }
        public object? Errors { get; set; }

        public static ApiResponse<T> Ok(T data, PaginationMetadata? pagination = null, string message = "Request processed successfully")
        {
            return new ApiResponse<T> { Success = true, Message = message, Data = data, Pagination = pagination };
        }

        public static ApiResponse<T> NotFound(string message = "Resource not found")
        {
            return new ApiResponse<T> { Success = false, Message = message, Errors = "404" };
        }
    }

    public class CourseResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public int SemesterId { get; set; }
        public List<EnrollmentResponse>? Enrollments { get; set; }
        public List<StudentResponse>? Students { get; set; }
        public SemesterResponse? Semester { get; set; }
    }

    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = null!;
        public StudentResponse? Student { get; set; }
        public CourseResponse? Course { get; set; }
    }

    public class SemesterResponse
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<CourseResponse>? Courses { get; set; }
    }

    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public List<EnrollmentResponse>? Enrollments { get; set; }
    }

    public class SubjectResponse
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = null!;
        public string SubjectName { get; set; } = null!;
        public int Credit { get; set; }
    }
}
