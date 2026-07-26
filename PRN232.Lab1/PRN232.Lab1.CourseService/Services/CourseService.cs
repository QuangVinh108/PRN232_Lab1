using PRN232.Lab1.CourseService.Entities;
using PRN232.Lab1.CourseService.IRepository;
using PRN232.Lab1.CourseService.BusinessModels;
using PRN232.Lab1.CourseService.Grpc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab1.CourseService.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;
        private readonly StudentGrpcService.StudentGrpcServiceClient _studentGrpcClient;

        public CourseService(ICourseRepository repository, StudentGrpcService.StudentGrpcServiceClient studentGrpcClient)
        {
            _repository = repository;
            _studentGrpcClient = studentGrpcClient;
        }

        public async Task<(IEnumerable<CourseBusinessModel> Items, int TotalCount)> GetAllCoursesAsync(string? search, string? sort, int page, int size, string? expand)
        {
            var result = await _repository.GetAllCoursesAsync(search, sort, page, size, expand);

            var mappedItems = result.Items.Select(c => new CourseBusinessModel
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                SemesterId = c.SemesterId,
                Semester = c.Semester != null ? new SemesterBusinessModel
                {
                    SemesterId = c.Semester.SemesterId,
                    SemesterName = c.Semester.SemesterName,
                    StartDate = c.Semester.StartDate,
                    EndDate = c.Semester.EndDate
                } : null,
                Enrollments = c.Enrollments?.Select(e => new EnrollmentBusinessModel
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Course = null
                }).ToList(),
                Students = new List<StudentBusinessModel>()
            }).ToList();

            if (!string.IsNullOrWhiteSpace(expand) && expand.Contains("student", System.StringComparison.OrdinalIgnoreCase))
            {
                var studentIds = mappedItems
                    .Where(c => c.Enrollments != null)
                    .SelectMany(c => c.Enrollments!)
                    .Select(e => e.StudentId)
                    .Distinct()
                    .ToList();

                if (studentIds.Any())
                {
                    try
                    {
                        var grpcRequest = new GetStudentsByIdsRequest();
                        grpcRequest.StudentIds.AddRange(studentIds);
                        var grpcResponse = await _studentGrpcClient.GetStudentsByIdsAsync(grpcRequest);
                        var studentMap = grpcResponse.Students.ToDictionary(s => s.StudentId, s => s);

                        foreach (var c in mappedItems)
                        {
                            if (c.Enrollments != null)
                            {
                                foreach (var e in c.Enrollments)
                                {
                                    if (studentMap.TryGetValue(e.StudentId, out var studentProto))
                                    {
                                        var studentModel = new StudentBusinessModel
                                        {
                                            StudentId = studentProto.StudentId,
                                            StudentCode = studentProto.StudentCode,
                                            FullName = studentProto.FullName,
                                            Email = studentProto.Email,
                                            DateOfBirth = System.DateTime.TryParse(studentProto.DateOfBirth, out var dob) ? dob : System.DateTime.MinValue
                                        };
                                        e.Student = studentModel;
                                    }
                                }

                                c.Students = c.Enrollments
                                    .Where(e => e.Student != null)
                                    .Select(e => e.Student!)
                                    .ToList();
                            }
                        }
                    }
                    catch (System.Exception)
                    {
                        // Fallback
                    }
                }
            }

            return (mappedItems, result.TotalCount);
        }

        public async Task<CourseBusinessModel?> GetCourseByIdAsync(int id, string? expand = null)
        {
            var c = await _repository.GetCourseByIdAsync(id, expand);
            if (c == null) return null;

            var model = new CourseBusinessModel
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                SemesterId = c.SemesterId,
                Semester = c.Semester != null ? new SemesterBusinessModel
                {
                    SemesterId = c.Semester.SemesterId,
                    SemesterName = c.Semester.SemesterName,
                    StartDate = c.Semester.StartDate,
                    EndDate = c.Semester.EndDate
                } : null,
                Enrollments = c.Enrollments != null && c.Enrollments.Any() ? c.Enrollments.Select(e => new EnrollmentBusinessModel
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Course = null
                }).ToList() : null,
                Students = new List<StudentBusinessModel>()
            };

            if (!string.IsNullOrWhiteSpace(expand) && expand.Contains("student", System.StringComparison.OrdinalIgnoreCase) && model.Enrollments != null)
            {
                var studentIds = model.Enrollments.Select(e => e.StudentId).Distinct().ToList();
                if (studentIds.Any())
                {
                    try
                    {
                        var grpcRequest = new GetStudentsByIdsRequest();
                        grpcRequest.StudentIds.AddRange(studentIds);
                        var grpcResponse = await _studentGrpcClient.GetStudentsByIdsAsync(grpcRequest);
                        var studentMap = grpcResponse.Students.ToDictionary(s => s.StudentId, s => s);

                        foreach (var e in model.Enrollments)
                        {
                            if (studentMap.TryGetValue(e.StudentId, out var studentProto))
                            {
                                e.Student = new StudentBusinessModel
                                {
                                    StudentId = studentProto.StudentId,
                                    StudentCode = studentProto.StudentCode,
                                    FullName = studentProto.FullName,
                                    Email = studentProto.Email,
                                    DateOfBirth = System.DateTime.TryParse(studentProto.DateOfBirth, out var dob) ? dob : System.DateTime.MinValue
                                };
                            }
                        }

                        model.Students = model.Enrollments
                            .Where(e => e.Student != null)
                            .Select(e => e.Student!)
                            .ToList();
                    }
                    catch (System.Exception)
                    {
                        // Fallback
                    }
                }
            }

            return model;
        }

        public async Task<CourseBusinessModel> CreateCourseAsync(CourseBusinessModel model)
        {
            var course = new Course
            {
                CourseName = model.CourseName,
                SemesterId = model.SemesterId
            };

            var created = await _repository.CreateCourseAsync(course);
            model.CourseId = created.CourseId;
            return model;
        }

        public async Task<bool> UpdateCourseAsync(int id, CourseBusinessModel model)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null) return false;

            course.CourseName = model.CourseName;
            course.SemesterId = model.SemesterId;

            await _repository.UpdateCourseAsync(course);
            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null) return false;

            await _repository.DeleteCourseAsync(id);
            return true;
        }
    }
}
