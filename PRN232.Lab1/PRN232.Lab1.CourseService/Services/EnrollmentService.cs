using PRN232.Lab1.CourseService.Entities;
using PRN232.Lab1.CourseService.IRepository;
using PRN232.Lab1.CourseService.BusinessModels;
using PRN232.Lab1.CourseService.Grpc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab1.CourseService.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repository;
        private readonly StudentGrpcService.StudentGrpcServiceClient _studentGrpcClient;

        public EnrollmentService(IEnrollmentRepository repository, StudentGrpcService.StudentGrpcServiceClient studentGrpcClient)
        {
            _repository = repository;
            _studentGrpcClient = studentGrpcClient;
        }

        public async Task<(IEnumerable<EnrollmentBusinessModel> Items, int TotalCount)> GetAllEnrollmentsAsync(string? search, string? sort, int page, int size, string? expand)
        {
            var result = await _repository.GetAllEnrollmentsAsync(search, sort, page, size, expand);

            var mappedItems = result.Items.Select(e => new EnrollmentBusinessModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Course = e.Course != null ? new CourseBusinessModel
                {
                    CourseId = e.Course.CourseId,
                    CourseName = e.Course.CourseName,
                    SemesterId = e.Course.SemesterId
                } : null
            }).ToList();

            if (!string.IsNullOrWhiteSpace(expand) && expand.Contains("student", System.StringComparison.OrdinalIgnoreCase))
            {
                var studentIds = mappedItems.Select(m => m.StudentId).Distinct().ToList();
                if (studentIds.Any())
                {
                    try
                    {
                        var grpcRequest = new GetStudentsByIdsRequest();
                        grpcRequest.StudentIds.AddRange(studentIds);
                        var grpcResponse = await _studentGrpcClient.GetStudentsByIdsAsync(grpcRequest);
                        var studentMap = grpcResponse.Students.ToDictionary(s => s.StudentId, s => s);

                        foreach (var item in mappedItems)
                        {
                            if (studentMap.TryGetValue(item.StudentId, out var studentProto))
                            {
                                item.Student = new StudentBusinessModel
                                {
                                    StudentId = studentProto.StudentId,
                                    StudentCode = studentProto.StudentCode,
                                    FullName = studentProto.FullName,
                                    Email = studentProto.Email,
                                    DateOfBirth = System.DateTime.TryParse(studentProto.DateOfBirth, out var dob) ? dob : System.DateTime.MinValue
                                };
                            }
                        }
                    }
                    catch (System.Exception)
                    {
                        // Fallback or log if student-service is unavailable
                    }
                }
            }

            return (mappedItems, result.TotalCount);
        }

        public async Task<EnrollmentBusinessModel?> GetEnrollmentByIdAsync(int id, string? expand = null)
        {
            var e = await _repository.GetEnrollmentByIdAsync(id, expand);
            if (e == null) return null;

            var model = new EnrollmentBusinessModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Course = e.Course != null ? new CourseBusinessModel
                {
                    CourseId = e.Course.CourseId,
                    CourseName = e.Course.CourseName,
                    SemesterId = e.Course.SemesterId
                } : null
            };

            if (!string.IsNullOrWhiteSpace(expand) && expand.Contains("student", System.StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var grpcResponse = await _studentGrpcClient.GetStudentByIdAsync(new GetStudentRequest { StudentId = e.StudentId });
                    if (grpcResponse.Exists)
                    {
                        model.Student = new StudentBusinessModel
                        {
                            StudentId = grpcResponse.StudentId,
                            StudentCode = grpcResponse.StudentCode,
                            FullName = grpcResponse.FullName,
                            Email = grpcResponse.Email,
                            DateOfBirth = System.DateTime.TryParse(grpcResponse.DateOfBirth, out var dob) ? dob : System.DateTime.MinValue
                        };
                    }
                }
                catch (System.Exception)
                {
                    // Fallback
                }
            }

            return model;
        }

        public async Task<EnrollmentBusinessModel?> CreateEnrollmentAsync(EnrollmentBusinessModel model)
        {
            // Verify student existence through gRPC first
            var checkResponse = await _studentGrpcClient.CheckStudentExistsAsync(new CheckStudentRequest { StudentId = model.StudentId });
            if (!checkResponse.Exists)
            {
                throw new System.ArgumentException($"Student with ID {model.StudentId} does not exist.");
            }

            var enrollment = new Enrollment
            {
                StudentId = model.StudentId,
                CourseId = model.CourseId,
                EnrollDate = model.EnrollDate,
                Status = model.Status
            };

            var created = await _repository.CreateEnrollmentAsync(enrollment);
            model.EnrollmentId = created.EnrollmentId;
            return model;
        }

        public async Task<bool> UpdateEnrollmentAsync(int id, EnrollmentBusinessModel model)
        {
            var enrollment = await _repository.GetEnrollmentByIdAsync(id);
            if (enrollment == null) return false;

            // Verify student existence through gRPC
            var checkResponse = await _studentGrpcClient.CheckStudentExistsAsync(new CheckStudentRequest { StudentId = model.StudentId });
            if (!checkResponse.Exists)
            {
                throw new System.ArgumentException($"Student with ID {model.StudentId} does not exist.");
            }

            enrollment.StudentId = model.StudentId;
            enrollment.CourseId = model.CourseId;
            enrollment.EnrollDate = model.EnrollDate;
            enrollment.Status = model.Status;

            await _repository.UpdateEnrollmentAsync(enrollment);
            return true;
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _repository.GetEnrollmentByIdAsync(id);
            if (enrollment == null) return false;

            await _repository.DeleteEnrollmentAsync(id);
            return true;
        }
    }
}
