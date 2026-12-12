using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IStudentService
    {
        Task<StudentDetailDto> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default);
        Task<WithPagination<StudentSummaryDto>> GetAllStudentsAsync(int page = 1, int perPage = 10, string? searchKey = null, CancellationToken cancellationToken = default);
        Task<StudentDetailDto> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    }
}
