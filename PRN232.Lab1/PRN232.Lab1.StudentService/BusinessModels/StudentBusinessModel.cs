using System;

namespace PRN232.Lab1.StudentService.BusinessModels
{
    public class StudentBusinessModel
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
    }
}
