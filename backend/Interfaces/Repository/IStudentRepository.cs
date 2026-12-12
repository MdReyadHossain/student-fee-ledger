using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.Entities;

namespace backend.Interfaces.Repository
{
    public interface IStudentRepository
    {
        Task<bool> ExistsByMobileAndProgramAsync(string mobile, long programId, CancellationToken cancellationToken = default);
        Task<Student> CreateEnrollmentAsync(Student student, CancellationToken cancellationToken = default);
        Task<WithPagination<Student>> GetPaginatedStudentsAsync(int page, int perPage, string? searchKey, CancellationToken cancellationToken = default);
        Task<Student?> GetByIdWithDetailsAsync(long studentId, CancellationToken cancellationToken = default);
    }
}
