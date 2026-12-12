using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("courses")]
    public class CoursesController : ControllerBase
    {
        private readonly IProgramService _programService;

        public CoursesController(IProgramService programService)
        {
            _programService = programService;
        }

        [HttpPatch("{courseId:long}")]
        [ProducesResponseType(typeof(CourseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CourseDto>> UpdateCourseFee(long courseId, [FromBody] UpdateCourseFeeRequest request, CancellationToken cancellationToken)
        {
            var updated = await _programService.UpdateCourseFeeAsync(courseId, request, cancellationToken);
            return Ok(updated);
        }
    }
}
