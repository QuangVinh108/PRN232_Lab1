using Microsoft.AspNetCore.Mvc;
using PRN232.Lab1.Services.IService;
using System;
using System.Linq;
using System.Threading.Tasks;
using Asp.Versioning;
using PRN232.Lab1.API.RequestModels;
using PRN232.Lab1.API.ResponseModels;

using Microsoft.AspNetCore.Authorization;

namespace PRN232.Lab1.API.Controllers.V2
{
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/students")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents([FromQuery] StudentQueryParameters queryParams)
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

            // In V2, we return a customized response with an "apiVersion": "v2" header/property or age
            var responseModels = result.Items.Select(s => new
            {
                s.StudentId,
                s.StudentCode,
                s.FullName,
                s.Email,
                s.DateOfBirth,
                Age = DateTime.UtcNow.Year - s.DateOfBirth.Year,
                ApiVersion = "v2"
            });

            return Ok(ApiResponse<object>.Ok(responseModels, metadata, "Request processed successfully via API V2"));
        }
    }
}
