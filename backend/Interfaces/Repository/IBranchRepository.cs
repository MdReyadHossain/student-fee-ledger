using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.Entities;

namespace backend.Interfaces.Repository
{
    public interface IBranchRepository
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<List<string>> GetAllCodesAsync(CancellationToken cancellationToken = default);
        Task<List<Branch>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Branch?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Branch> CreateWithCounterAsync(Branch branch, CancellationToken cancellationToken = default);
    }
}
