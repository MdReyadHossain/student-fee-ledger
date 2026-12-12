using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IStudentService
    {
        Task<ServiceReturn<StudentDetailDto>> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default);
        Task<ServiceReturn<WithPagination<StudentSummaryDto>>> GetAllStudentsAsync(int page = 1, int perPage = 10, string? searchKey = null, CancellationToken cancellationToken = default);
        Task<ServiceReturn<StudentDetailDto>> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    }
}
