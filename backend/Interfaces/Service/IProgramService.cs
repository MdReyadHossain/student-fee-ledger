using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IProgramService
    {
        Task<ProgramDto> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProgramDto>> GetAllProgramsAsync(CancellationToken cancellationToken = default);
        Task<CourseDto> UpdateCourseFeeAsync(long courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default);
    }
}
