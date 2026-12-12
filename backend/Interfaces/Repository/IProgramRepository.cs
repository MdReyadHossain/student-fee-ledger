using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.Entities;

namespace backend.Interfaces.Repository
{
    public interface IProgramRepository
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Models.Entities.Program?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<Models.Entities.Program>> GetAllWithCoursesAsync(CancellationToken cancellationToken = default);
        Task<Models.Entities.Program> CreateWithCoursesAsync(Models.Entities.Program program, CancellationToken cancellationToken = default);
        Task<List<Course>> GetCoursesByIdsAsync(IReadOnlyList<long> courseIds, CancellationToken cancellationToken = default);
        Task<Course?> GetCourseByIdAsync(long courseId, CancellationToken cancellationToken = default);
        Task UpdateCourseAsync(Course course, CancellationToken cancellationToken = default);
    }
}
