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
        private readonly IReportService _reportService;

        public BranchesController(IBranchService branchService, IReportService reportService)
        {
            _branchService = branchService;
            _reportService = reportService;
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

        [HttpGet("{branchId:long}/collections")]
        public async Task<IActionResult> GetDailyCollection(
            long branchId,
            [FromQuery] string? date,
            CancellationToken cancellationToken)
        {
            try
            {
                var reportService = await _reportService.GetDailyCollectionAsync(branchId, date, cancellationToken);
                if (reportService.Success)
                {
                    return StatusCode(reportService.StatusCode, ApiResponse<DailyCollectionReportDto>.SuccessResponse(reportService.StatusCode, reportService.Message, reportService.Data));
                }
                return StatusCode(reportService.StatusCode, ApiResponse<DailyCollectionReportDto>.FailureResponse(reportService.StatusCode, reportService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<DailyCollectionReportDto>.FailureResponse());
            }
        }

        [HttpGet("{branchId:long}/due-report")]
        public async Task<IActionResult> GetBranchDueReport(
            long branchId,
            CancellationToken cancellationToken)
        {
            try
            {
                var reportService = await _reportService.GetBranchDueReportAsync(branchId, cancellationToken);
                if (reportService.Success)
                {
                    return StatusCode(reportService.StatusCode, ApiResponse<BranchDueReportDto>.SuccessResponse(reportService.StatusCode, reportService.Message, reportService.Data));
                }
                return StatusCode(reportService.StatusCode, ApiResponse<BranchDueReportDto>.FailureResponse(reportService.StatusCode, reportService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<BranchDueReportDto>.FailureResponse());
            }
        }
    }
}
