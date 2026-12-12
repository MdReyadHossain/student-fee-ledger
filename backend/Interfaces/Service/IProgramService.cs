using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IProgramService
    {
        Task<ServiceReturn<ProgramDto>> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default);
        Task<ServiceReturn<List<ProgramDto>>> GetAllProgramsAsync(CancellationToken cancellationToken = default);
        Task<ServiceReturn<CourseDto>> UpdateCourseFeeAsync(long courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default);
    }
}
