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
    [Route("branches")]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;

        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] CreateBranchRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var branchService = await _branchService.CreateBranchAsync(request, cancellationToken);
                if (branchService.Success)
                {
                    return StatusCode(branchService.StatusCode, ApiResponse<BranchDto>.SuccessResponse(branchService.StatusCode, branchService.Message, branchService.Data));
                }
                return StatusCode(branchService.StatusCode, ApiResponse<BranchDto>.FailureResponse(branchService.StatusCode, branchService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<BranchDto>.FailureResponse());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBranches(CancellationToken cancellationToken)
        {
            try
            {
                var branchService = await _branchService.GetAllBranchesAsync(cancellationToken);
                if (branchService.Success)
                {
                    return StatusCode(branchService.StatusCode, ApiResponse<List<BranchDto>>.SuccessResponse(branchService.StatusCode, branchService.Message, branchService.Data));
                }
                return StatusCode(branchService.StatusCode, ApiResponse<List<BranchDto>>.FailureResponse(branchService.StatusCode, branchService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<List<BranchDto>>.FailureResponse());
            }
        }
    }
}
