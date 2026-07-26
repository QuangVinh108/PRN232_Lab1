using System;
using System.ComponentModel.DataAnnotations;
using PRN232.Lab1.StudentService.Validators;

namespace PRN232.Lab1.StudentService.RequestModels
{
    public class StudentRequest
    {
        [Required(ErrorMessage = "Student Code is required")]
        [FptuStudentCode(ErrorMessage = "Student Code must follow FPTU style format (e.g., SE19886, CE18793)")]
        public string StudentCode { get; set; } = null!;

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime? DateOfBirth { get; set; }
    }
}
