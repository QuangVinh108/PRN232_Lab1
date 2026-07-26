using PRN232.Lab1.StudentService.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRN232.Lab1.StudentService.IRepository
{
    public interface IStudentRepository
    {
        Task<(IEnumerable<Student> Items, int TotalCount)> GetAllStudentsAsync(string? search, string? sort, int page, int size, string? expand);
        Task<Student?> GetStudentByIdAsync(int id, string? expand = null);
        Task<Student> CreateStudentAsync(Student student);
        Task UpdateStudentAsync(Student student);
        Task DeleteStudentAsync(int id);
    }
}
