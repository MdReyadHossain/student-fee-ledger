using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IReportService
    {
        Task<ServiceReturn<DailyCollectionReportDto>> GetDailyCollectionAsync(
            long branchId,
            string? date,
            CancellationToken cancellationToken = default);

        Task<ServiceReturn<BranchDueReportDto>> GetBranchDueReportAsync(
            long branchId,
            CancellationToken cancellationToken = default);
    }
}
