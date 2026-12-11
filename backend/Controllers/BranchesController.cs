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
    [Route("branches")]
    public class BranchesController : ControllerBase
    {
        private readonly IBranchService _branchService;

        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(BranchDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BranchDto>> CreateBranch([FromBody] CreateBranchRequest request, CancellationToken cancellationToken)
        {
            var branch = await _branchService.CreateBranchAsync(request, cancellationToken);
            return Created($"/branches/{branch.Id}", branch);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<BranchDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<BranchDto>>> GetAllBranches(CancellationToken cancellationToken)
        {
            var branches = await _branchService.GetAllBranchesAsync(cancellationToken);
            return Ok(branches);
        }
    }
}
