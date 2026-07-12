using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using PRN232.Lab1.API.RequestModels;
using PRN232.Lab1.API.ResponseModels;
using PRN232.Lab1.Services.IService;
using System.Dynamic;
using System.Reflection;

namespace PRN232.Lab1.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        // Tiêm IStudentService vào Controller
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        /// <summary>
        /// Get a paginated list of students with optional search, sorting, filtering, and relation expansion
        /// </summary>
        /// <param name="queryParams">The query parameter options for search, sort, page, size, fields, and expand</param>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllStudents(
            [FromQuery] StudentQueryParameters queryParams,
            [FromHeader(Name = "X-Request-Id")] string? requestId = null)
        {
            // 1. Lấy dữ liệu từ Service (Nhớ truyền thêm queryParams.Expand)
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

            // 2. Map sang Response Model
            var responseModels = result.Items.Select(s => new StudentResponse
            {
                StudentId = s.StudentId,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                // Nếu s.Enrollments có dữ liệu (do Expansion), map nó sang, nếu không thì để null
                Enrollments = s.Enrollments?.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status
                }).ToList()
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
                            shapedObj.Add(property.Name, property.GetValue(student));
                        }
                    }
                    shapedData.Add((ExpandoObject)shapedObj);
                }

                return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(shapedData, metadata));
            }

            // Nếu không có yêu cầu Selection, trả về nguyên bản
            return Ok(ApiResponse<IEnumerable<StudentResponse>>.Ok(responseModels, metadata));
        }

        // GET: api/students/{id}
        /// <summary>
        /// Get student details by ID
        /// </summary>
        /// <param name="id">ID of the student to retrieve</param>
        /// <param name="expand">Expand related entities (e.g. 'enrollments')</param>
        [HttpGet("{id:int}", Name = "GetStudentById")]
        [Authorize]
        public async Task<IActionResult> GetStudentById([FromRoute] int id, [FromQuery] string? expand)
        {
            // 1. Lấy dữ liệu từ Service (Trả về StudentBusinessModel)
            var student = await _studentService.GetStudentByIdAsync(id, expand);

            // 2. Trả về 404 Not Found nếu không có dữ liệu
            if (student == null)
            {
                return NotFound(ApiResponse<StudentResponse>.NotFound($"Student with ID {id} not found."));
            }

            // 3. Map từ Business Model sang Response Model
            var responseModel = new StudentResponse
            {
                StudentId = student.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Enrollments = student.Enrollments?.Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status
                }).ToList()
            };

            // 4. Trả về 200 OK nếu tìm thấy
            return Ok(ApiResponse<StudentResponse>.Ok(responseModel));
        }

        // POST: api/students
        /// <summary>
        /// Create a new student profile
        /// </summary>
        /// <param name="request">The student creation request body</param>
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> CreateStudent([FromBody] StudentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new Services.BusinessModels.StudentBusinessModel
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
                DateOfBirth = createdStudent.DateOfBirth
            };

            return CreatedAtAction(nameof(GetStudentById), new { id = responseModel.StudentId }, ApiResponse<StudentResponse>.Ok(responseModel));
        }

        // PUT: api/students/{id}
        /// <summary>
        /// Update an existing student profile by ID
        /// </summary>
        /// <param name="id">ID of the student to update</param>
        /// <param name="request">The student update request body</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> UpdateStudent([FromRoute] int id, [FromBody] StudentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = new Services.BusinessModels.StudentBusinessModel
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
        /// <summary>
        /// Delete an existing student profile by ID
        /// </summary>
        /// <param name="id">ID of the student to delete</param>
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
