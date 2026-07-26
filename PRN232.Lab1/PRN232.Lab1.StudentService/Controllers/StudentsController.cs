using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using PRN232.Lab1.StudentService.RequestModels;
using PRN232.Lab1.StudentService.ResponseModels;
using PRN232.Lab1.StudentService.Services;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PRN232.Lab1.StudentService.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllStudents(
            [FromQuery] StudentQueryParameters queryParams,
            [FromHeader(Name = "X-Request-Id")] string? requestId = null)
        {
            var result = await _studentService.GetAllStudentsAsync(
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

            var responseModels = result.Items.Select(s => new StudentResponse
            {
                StudentId = s.StudentId,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                Enrollments = null
            });

            if (!string.IsNullOrWhiteSpace(queryParams.Fields))
            {
                var fields = queryParams.Fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower());
                var shapedData = new List<ExpandoObject>();

                foreach (var student in responseModels)
                {
                    var shapedObj = new ExpandoObject() as IDictionary<string, object>;
                    var properties = typeof(StudentResponse).GetProperties(BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                    foreach (var property in properties)
                    {
                        if (fields.Contains(property.Name.ToLower()))
                        {
                            shapedObj.Add(property.Name, property.GetValue(student)!);
                        }
                    }
                    shapedData.Add((ExpandoObject)shapedObj);
                }

                return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(shapedData, metadata));
            }

            return Ok(ApiResponse<IEnumerable<StudentResponse>>.Ok(responseModels, metadata));
        }

        // GET: api/students/{id}
        [HttpGet("{id:int}", Name = "GetStudentById")]
        [Authorize]
        public async Task<IActionResult> GetStudentById([FromRoute] int id, [FromQuery] string? expand)
        {
            var student = await _studentService.GetStudentByIdAsync(id, expand);

            if (student == null)
            {
                return NotFound(ApiResponse<StudentResponse>.NotFound($"Student with ID {id} not found."));
            }

            var responseModel = new StudentResponse
            {
                StudentId = student.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Enrollments = null
            };

            return Ok(ApiResponse<StudentResponse>.Ok(responseModel));
        }

        // POST: api/students
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> CreateStudent([FromBody] StudentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new BusinessModels.StudentBusinessModel
            {
                StudentCode = request.StudentCode,
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth!.Value
            };

            var createdStudent = await _studentService.CreateStudentAsync(model);
            
            var responseModel = new StudentResponse
            {
                StudentId = createdStudent.StudentId,
                StudentCode = createdStudent.StudentCode,
                FullName = createdStudent.FullName,
                Email = createdStudent.Email,
                DateOfBirth = createdStudent.DateOfBirth,
                Enrollments = null
            };

            return CreatedAtAction(nameof(GetStudentById), new { id = responseModel.StudentId }, ApiResponse<StudentResponse>.Ok(responseModel));
        }

        // PUT: api/students/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> UpdateStudent([FromRoute] int id, [FromBody] StudentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new BusinessModels.StudentBusinessModel
            {
                StudentCode = request.StudentCode,
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth!.Value
            };

            var isUpdated = await _studentService.UpdateStudentAsync(id, model);

            if (!isUpdated)
            {
                return NotFound(ApiResponse<string>.NotFound($"Student with ID {id} not found."));
            }

            return NoContent();
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteStudent([FromRoute] int id)
        {
            var isDeleted = await _studentService.DeleteStudentAsync(id);

            if (!isDeleted)
            {
                return NotFound(ApiResponse<string>.NotFound($"Student with ID {id} not found."));
            }

            return NoContent();
        }
    }
}
