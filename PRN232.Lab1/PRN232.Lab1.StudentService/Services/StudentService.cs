using PRN232.Lab1.StudentService.Entities;
using PRN232.Lab1.StudentService.IRepository;
using PRN232.Lab1.StudentService.BusinessModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab1.StudentService.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<(IEnumerable<StudentBusinessModel> Items, int TotalCount)> GetAllStudentsAsync(string? search, string? sort, int page, int size, string? expand)
        {
            var result = await _repository.GetAllStudentsAsync(search, sort, page, size, expand);

            var mappedItems = result.Items.Select(s => new StudentBusinessModel
            {
                StudentId = s.StudentId,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            });

            return (mappedItems, result.TotalCount);
        }

        public async Task<StudentBusinessModel?> GetStudentByIdAsync(int id, string? expand = null)
        {
            var s = await _repository.GetStudentByIdAsync(id, expand);
            if (s == null) return null;

            return new StudentBusinessModel
            {
                StudentId = s.StudentId,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            };
        }

        public async Task<StudentBusinessModel> CreateStudentAsync(StudentBusinessModel model)
        {
            var student = new Student
            {
                StudentCode = model.StudentCode,
                FullName = model.FullName,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth
            };

            var created = await _repository.CreateStudentAsync(student);
            model.StudentId = created.StudentId;
            return model;
        }

        public async Task<bool> UpdateStudentAsync(int id, StudentBusinessModel model)
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null) return false;

            student.StudentCode = model.StudentCode;
            student.FullName = model.FullName;
            student.Email = model.Email;
            student.DateOfBirth = model.DateOfBirth;

            await _repository.UpdateStudentAsync(student);
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null) return false;

            await _repository.DeleteStudentAsync(id);
            return true;
        }
    }
}
