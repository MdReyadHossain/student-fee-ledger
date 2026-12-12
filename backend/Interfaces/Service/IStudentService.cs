using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IStudentService
    {
        Task<StudentDetailDto> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StudentSummaryDto>> GetAllStudentsAsync(string? search, CancellationToken cancellationToken = default);
        Task<StudentDetailDto> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    }
}
