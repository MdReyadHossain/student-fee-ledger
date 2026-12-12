using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IBranchService
    {
        Task<BranchDto> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<BranchDto>> GetAllBranchesAsync(CancellationToken cancellationToken = default);
    }
}
