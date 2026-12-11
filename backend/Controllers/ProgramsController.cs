using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_asp_template.Controllers
{
    [ApiController]
    [Route("programs")]
    public class ProgramsController : ControllerBase
    {
        private readonly IProgramService _programService;

        public ProgramsController(IProgramService programService)
        {
            _programService = programService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProgramDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ProgramDto>> CreateProgram([FromBody] CreateProgramRequest request, CancellationToken cancellationToken)
        {
            var program = await _programService.CreateProgramAsync(request, cancellationToken);
            return Created($"/programs/{program.Id}", program);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProgramDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ProgramDto>>> GetAllPrograms(CancellationToken cancellationToken)
        {
            var programs = await _programService.GetAllProgramsAsync(cancellationToken);
            return Ok(programs);
        }
    }
}
