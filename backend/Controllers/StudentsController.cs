using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("students")]
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost]
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollStudentRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var studentService = await _studentService.EnrollStudentAsync(request, cancellationToken);
                if (studentService.Success)
                {
                    return StatusCode(studentService.StatusCode, ApiResponse<StudentDetailDto>.SuccessResponse(studentService.StatusCode, studentService.Message, studentService.Data));
                }
                return StatusCode(studentService.StatusCode, ApiResponse<StudentDetailDto>.FailureResponse(studentService.StatusCode, studentService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<StudentDetailDto>.FailureResponse());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents(
            [FromQuery] int page = 1,
            [FromQuery] int perPage = CoreConstant.PER_PAGE_ITEMS,
            [FromQuery] string searchKey = "",
            [FromQuery] string search = "",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var effectiveSearch = !string.IsNullOrWhiteSpace(searchKey) ? searchKey : search;
                var studentService = await _studentService.GetAllStudentsAsync(page, perPage, effectiveSearch, cancellationToken);
                if (studentService.Success)
                {
                    return StatusCode(studentService.StatusCode, ApiResponse<WithPagination<StudentSummaryDto>>.SuccessResponse(studentService.StatusCode, studentService.Message, studentService.Data));
                }
                return StatusCode(studentService.StatusCode, ApiResponse<WithPagination<StudentSummaryDto>>.FailureResponse(studentService.StatusCode, studentService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<WithPagination<StudentSummaryDto>>.FailureResponse());
            }
        }

        [HttpGet("{studentId:long}")]
        public async Task<IActionResult> GetStudentById(long studentId, CancellationToken cancellationToken)
        {
            try
            {
                var studentService = await _studentService.GetStudentByIdAsync(studentId, cancellationToken);
                if (studentService.Success)
                {
                    return StatusCode(studentService.StatusCode, ApiResponse<StudentDetailDto>.SuccessResponse(studentService.StatusCode, studentService.Message, studentService.Data));
                }
                return StatusCode(studentService.StatusCode, ApiResponse<StudentDetailDto>.FailureResponse(studentService.StatusCode, studentService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<StudentDetailDto>.FailureResponse());
            }
        }
    }
}
