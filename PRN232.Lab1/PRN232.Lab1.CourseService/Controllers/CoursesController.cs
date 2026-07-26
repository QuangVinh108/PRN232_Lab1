using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using PRN232.Lab1.CourseService.RequestModels;
using PRN232.Lab1.CourseService.ResponseModels;
using PRN232.Lab1.CourseService.Services;
using PRN232.Lab1.CourseService.BusinessModels;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PRN232.Lab1.CourseService.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllCourses([FromQuery] CourseQueryParameters queryParams)
        {
            var result = await _courseService.GetAllCoursesAsync(
                queryParams.Search,
                queryParams.Sort,
                queryParams.Page,
                queryParams.Size,
                queryParams.Expand);

            var totalPages = (int)Math.Ceiling(result.TotalCount / (double)queryParams.Size);
            var metadata = new PaginationMetadata
            {
                Page = queryParams.Page,
                PageSize = queryParams.Size,
                TotalItems = result.TotalCount,
                TotalPages = totalPages
            };

            var responseModels = result.Items.Select(c => new CourseResponse
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                SemesterId = c.SemesterId,
                Semester = c.Semester != null ? new SemesterResponse
                {
                    SemesterId = c.Semester.SemesterId,
                    SemesterName = c.Semester.SemesterName,
                    StartDate = c.Semester.StartDate,
                    EndDate = c.Semester.EndDate
                } : null,
                Enrollments = c.Enrollments?.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Student = e.Student != null ? new StudentResponse
                    {
                        StudentId = e.Student.StudentId,
                        StudentCode = e.Student.StudentCode,
                        FullName = e.Student.FullName,
                        Email = e.Student.Email,
                        DateOfBirth = e.Student.DateOfBirth
                    } : null
                }).ToList(),
                Students = c.Students?.Select(s => new StudentResponse
                {
                    StudentId = s.StudentId,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth
                }).ToList()
            });

            if (!string.IsNullOrWhiteSpace(queryParams.Fields))
            {
                var fields = queryParams.Fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower());
                var shapedData = new List<ExpandoObject>();

                foreach (var item in responseModels)
                {
                    var shapedObj = new ExpandoObject() as IDictionary<string, object>;
                    var properties = typeof(CourseResponse).GetProperties(BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                    foreach (var property in properties)
                    {
                        if (fields.Contains(property.Name.ToLower()))
                        {
                            shapedObj.Add(property.Name, property.GetValue(item)!);
                        }
                    }
                    shapedData.Add((ExpandoObject)shapedObj);
                }

                return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(shapedData, metadata));
            }

            return Ok(ApiResponse<IEnumerable<CourseResponse>>.Ok(responseModels, metadata));
        }

        [HttpGet("{id:int}", Name = "GetCourseById")]
        [Authorize]
        public async Task<IActionResult> GetCourseById(
            [FromRoute] int id, 
            [FromQuery] string? fields, 
            [FromQuery] string? expand,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var course = await _courseService.GetCourseByIdAsync(id, expand);

            if (course == null)
            {
                return NotFound(ApiResponse<CourseResponse>.NotFound($"Course with ID {id} not found."));
            }

            var responseModel = new CourseResponse
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId,
                Semester = course.Semester != null ? new SemesterResponse
                {
                    SemesterId = course.Semester.SemesterId,
                    SemesterName = course.Semester.SemesterName,
                    StartDate = course.Semester.StartDate,
                    EndDate = course.Semester.EndDate
                } : null,
                Enrollments = course.Enrollments?.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status,
                    Student = e.Student != null ? new StudentResponse
                    {
                        StudentId = e.Student.StudentId,
                        StudentCode = e.Student.StudentCode,
                        FullName = e.Student.FullName,
                        Email = e.Student.Email,
                        DateOfBirth = e.Student.DateOfBirth
                    } : null
                }).ToList(),
                Students = course.Students?.Select(s => new StudentResponse
                {
                    StudentId = s.StudentId,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth
                }).ToList()
            };

            PaginationMetadata? metadata = null;
            if (!string.IsNullOrWhiteSpace(expand))
            {
                if (expand.Contains("student", StringComparison.OrdinalIgnoreCase) && responseModel.Students != null)
                {
                    var totalItems = responseModel.Students.Count;
                    var paginatedStudents = responseModel.Students
                        .Skip((page - 1) * size)
                        .Take(size)
                        .ToList();
                    
                    responseModel.Students = paginatedStudents;
                    
                    var totalPages = (int)Math.Ceiling(totalItems / (double)size);
                    metadata = new PaginationMetadata
                    {
                        Page = page,
                        PageSize = size,
                        TotalItems = totalItems,
                        TotalPages = totalPages
                    };
                }
                else if (expand.Contains("enrollment", StringComparison.OrdinalIgnoreCase) && responseModel.Enrollments != null)
                {
                    var totalItems = responseModel.Enrollments.Count;
                    var paginatedEnrollments = responseModel.Enrollments
                        .Skip((page - 1) * size)
                        .Take(size)
                        .ToList();
                    
                    responseModel.Enrollments = paginatedEnrollments;
                    
                    var totalPages = (int)Math.Ceiling(totalItems / (double)size);
                    metadata = new PaginationMetadata
                    {
                        Page = page,
                        PageSize = size,
                        TotalItems = totalItems,
                        TotalPages = totalPages
                    };
                }
            }

            if (!string.IsNullOrWhiteSpace(fields))
            {
                var fieldList = fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower());
                var shapedObj = new ExpandoObject() as IDictionary<string, object>;
                var properties = typeof(CourseResponse).GetProperties(BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                foreach (var property in properties)
                {
                    if (fieldList.Contains(property.Name.ToLower()))
                    {
                        shapedObj.Add(property.Name, property.GetValue(responseModel)!);
                    }
                }

                return Ok(ApiResponse<dynamic>.Ok(shapedObj, metadata));
            }

            return Ok(ApiResponse<CourseResponse>.Ok(responseModel, metadata));
        }

        [HttpGet("{id:int}/enrollments")]
        [Authorize]
        public async Task<IActionResult> GetCourseEnrollments([FromRoute] int id, [FromQuery] string? expand)
        {
            var course = await _courseService.GetCourseByIdAsync(id, "student");

            if (course == null)
            {
                return NotFound(ApiResponse<IEnumerable<EnrollmentResponse>>.NotFound($"Course with ID {id} not found."));
            }

            var enrollments = course.Enrollments ?? new List<EnrollmentBusinessModel>();

            var responseModels = enrollments.Select(e => new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = (expand != null && expand.Contains("student", StringComparison.OrdinalIgnoreCase) && e.Student != null) 
                    ? new StudentResponse
                    {
                        StudentId = e.Student.StudentId,
                        StudentCode = e.Student.StudentCode,
                        FullName = e.Student.FullName,
                        Email = e.Student.Email,
                        DateOfBirth = e.Student.DateOfBirth
                    } : null,
                Course = null
            });

            return Ok(ApiResponse<IEnumerable<EnrollmentResponse>>.Ok(responseModels));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> CreateCourse([FromBody] CourseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new CourseBusinessModel
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId
            };

            var created = await _courseService.CreateCourseAsync(model);
            
            var response = new CourseResponse
            {
                CourseId = created.CourseId,
                CourseName = created.CourseName,
                SemesterId = created.SemesterId
            };

            return CreatedAtAction(nameof(GetCourseById), new { id = response.CourseId }, ApiResponse<CourseResponse>.Ok(response));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> UpdateCourse([FromRoute] int id, [FromBody] CourseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new CourseBusinessModel
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId
            };

            var isUpdated = await _courseService.UpdateCourseAsync(id, model);

            if (!isUpdated)
            {
                return NotFound(ApiResponse<string>.NotFound($"Course with ID {id} not found."));
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse([FromRoute] int id)
        {
            var isDeleted = await _courseService.DeleteCourseAsync(id);

            if (!isDeleted)
            {
                return NotFound(ApiResponse<string>.NotFound($"Course with ID {id} not found."));
            }

            return NoContent();
        }

        [HttpGet("{courseId:int}/students")]
        [Authorize]
        public async Task<IActionResult> GetCourseStudents([FromRoute] int courseId)
        {
            var course = await _courseService.GetCourseByIdAsync(courseId, "student");

            if (course == null)
            {
                return NotFound(ApiResponse<IEnumerable<StudentResponse>>.NotFound($"Course with ID {courseId} not found."));
            }

            var students = course.Students ?? new List<StudentBusinessModel>();

            var responseModels = students.Select(s => new StudentResponse
            {
                StudentId = s.StudentId,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                Enrollments = null
            });

            return Ok(ApiResponse<IEnumerable<StudentResponse>>.Ok(responseModels));
        }
    }
}
