using PRN232.Lab1.StudentService.BusinessModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRN232.Lab1.StudentService.Services
{
    public interface IStudentService
    {
        Task<(IEnumerable<StudentBusinessModel> Items, int TotalCount)> GetAllStudentsAsync(string? search, string? sort, int page, int size, string? expand);
        Task<StudentBusinessModel?> GetStudentByIdAsync(int id, string? expand = null);
        Task<StudentBusinessModel> CreateStudentAsync(StudentBusinessModel model);
        Task<bool> UpdateStudentAsync(int id, StudentBusinessModel model);
        Task<bool> DeleteStudentAsync(int id);
    }
}
