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
    [Route("courses")]
    public class CoursesController : Controller
    {
        private readonly IProgramService _programService;

        public CoursesController(IProgramService programService)
        {
            _programService = programService;
        }

        [HttpPatch("{courseId:long}")]
        public async Task<IActionResult> UpdateCourseFee(long courseId, [FromBody] UpdateCourseFeeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var courseService = await _programService.UpdateCourseFeeAsync(courseId, request, cancellationToken);
                if (courseService.Success)
                {
                    return StatusCode(courseService.StatusCode, ApiResponse<CourseDto>.SuccessResponse(courseService.StatusCode, courseService.Message, courseService.Data));
                }
                return StatusCode(courseService.StatusCode, ApiResponse<CourseDto>.FailureResponse(courseService.StatusCode, courseService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<CourseDto>.FailureResponse());
            }
        }
    }
}
