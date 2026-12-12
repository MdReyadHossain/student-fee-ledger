using System.Collections.Generic;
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
    [Route("programs")]
    public class ProgramsController : Controller
    {
        private readonly IProgramService _programService;

        public ProgramsController(IProgramService programService)
        {
            _programService = programService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProgram([FromBody] CreateProgramRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var programService = await _programService.CreateProgramAsync(request, cancellationToken);
                if (programService.Success)
                {
                    return StatusCode(programService.StatusCode, ApiResponse<ProgramDto>.SuccessResponse(programService.StatusCode, programService.Message, programService.Data));
                }
                return StatusCode(programService.StatusCode, ApiResponse<ProgramDto>.FailureResponse(programService.StatusCode, programService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<ProgramDto>.FailureResponse());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPrograms(CancellationToken cancellationToken)
        {
            try
            {
                var programService = await _programService.GetAllProgramsAsync(cancellationToken);
                if (programService.Success)
                {
                    return StatusCode(programService.StatusCode, ApiResponse<List<ProgramDto>>.SuccessResponse(programService.StatusCode, programService.Message, programService.Data));
                }
                return StatusCode(programService.StatusCode, ApiResponse<List<ProgramDto>>.FailureResponse(programService.StatusCode, programService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<List<ProgramDto>>.FailureResponse());
            }
        }
    }
}
