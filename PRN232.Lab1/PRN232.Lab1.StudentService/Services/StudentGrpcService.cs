using Grpc.Core;
using PRN232.Lab1.StudentService.Grpc;
using PRN232.Lab1.StudentService.IRepository;
using System.Threading.Tasks;

namespace PRN232.Lab1.StudentService.Services
{
    public class StudentGrpcService : Grpc.StudentGrpcService.StudentGrpcServiceBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentGrpcService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public override async Task<StudentResponse> GetStudentById(GetStudentRequest request, ServerCallContext context)
        {
            var student = await _studentRepository.GetStudentByIdAsync(request.StudentId);
            if (student == null)
            {
                return new StudentResponse { Exists = false };
            }

            return new StudentResponse
            {
                StudentId = student.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth.ToString("yyyy-MM-dd"),
                Exists = true
            };
        }

        public override async Task<CheckStudentResponse> CheckStudentExists(CheckStudentRequest request, ServerCallContext context)
        {
            var student = await _studentRepository.GetStudentByIdAsync(request.StudentId);
            return new CheckStudentResponse
            {
                Exists = student != null
            };
        }

        public override async Task<GetStudentsByIdsResponse> GetStudentsByIds(GetStudentsByIdsRequest request, ServerCallContext context)
        {
            var response = new GetStudentsByIdsResponse();
            foreach (var id in request.StudentIds)
            {
                var student = await _studentRepository.GetStudentByIdAsync(id);
                if (student != null)
                {
                    response.Students.Add(new StudentResponse
                    {
                        StudentId = student.StudentId,
                        StudentCode = student.StudentCode,
                        FullName = student.FullName,
                        Email = student.Email,
                        DateOfBirth = student.DateOfBirth.ToString("yyyy-MM-dd"),
                        Exists = true
                    });
                }
            }
            return response;
        }
    }
}
