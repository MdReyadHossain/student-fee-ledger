using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IBranchService
    {
        Task<ServiceReturn<BranchDto>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);
        Task<ServiceReturn<List<BranchDto>>> GetAllBranchesAsync(CancellationToken cancellationToken = default);
    }
}
