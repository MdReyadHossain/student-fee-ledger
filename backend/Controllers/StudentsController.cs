using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<StudentDetailDto>> EnrollStudent(
            [FromBody] EnrollStudentRequest request,
            CancellationToken cancellationToken)
        {
            var student = await _studentService.EnrollStudentAsync(request, cancellationToken);
            return Created($"/students/{student.Id}", student);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<WithPagination<StudentSummaryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<WithPagination<StudentSummaryDto>>>> GetAllStudents(
            [FromQuery] int page = 1,
            [FromQuery] int perPage = 10,
            [FromQuery] string? searchKey = null,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var effectiveSearch = !string.IsNullOrWhiteSpace(searchKey) ? searchKey : search;
            var paginated = await _studentService.GetAllStudentsAsync(page, perPage, effectiveSearch, cancellationToken);
            return Ok(ApiResponse<WithPagination<StudentSummaryDto>>.SuccessResponse(
                StatusCodes.Status200OK,
                "Successfully found data",
                paginated));
        }

        [HttpGet("{studentId:long}")]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentDetailDto>> GetStudentById(
            long studentId,
            CancellationToken cancellationToken)
        {
            var student = await _studentService.GetStudentByIdAsync(studentId, cancellationToken);
            return Ok(student);
        }
    }
}
