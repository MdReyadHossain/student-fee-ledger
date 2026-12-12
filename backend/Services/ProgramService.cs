using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Utils;
using backend.Interfaces.Repository;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using backend.Models.Entities;

namespace backend.Services
{
    public class ProgramService : IProgramService
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

        private readonly IProgramRepository _programRepository;
        private readonly ICacheService _cache;

        public ProgramService(IProgramRepository programRepository, ICacheService cache)
        {
            _programRepository = programRepository;
            _cache = cache;
        }

        public async Task<ServiceReturn<ProgramDto>> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, "Request body is required.");
            }

            var programName = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(programName))
            {
                return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, "Program name is required.");
            }

            if (programName.Length > 200)
            {
                return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, "Program name cannot exceed 200 characters.");
            }

            if (request.Courses is null || request.Courses.Count == 0)
            {
                return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, "At least one course is required.");
            }

            var seenCourseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var normalizedCourses = new List<(string Name, int Fee)>(request.Courses.Count);

            for (var i = 0; i < request.Courses.Count; i++)
            {
                var item = request.Courses[i];
                var courseName = item?.Name?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(courseName))
                {
                    return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, $"Course #{i + 1} name is required.");
                }

                if (courseName.Length > 200)
                {
                    return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, $"Course #{i + 1} name cannot exceed 200 characters.");
                }

                if (!seenCourseNames.Add(courseName))
                {
                    return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, $"Duplicate course name '{courseName}' in the same program.");
                }

                if (!item!.Fee.HasValue || item.Fee.Value < 0)
                {
                    return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_ERROR, $"Course '{courseName}' must have a non-negative integer fee.");
                }

                normalizedCourses.Add((courseName, item.Fee.Value));
            }

            if (await _programRepository.ExistsByNameAsync(programName, cancellationToken))
            {
                return ServiceReturn<ProgramDto>.Fail(CoreConstant.RESPONSE_CONFLICT, $"A program with name '{programName}' already exists.");
            }

            var now = DateTime.UtcNow;
            var program = new Models.Entities.Program
            {
                Name = programName,
                CreatedAt = now,
                Courses = normalizedCourses.Select(c => new Course
                {
                    Name = c.Name,
                    Fee = c.Fee,
                    CreatedAt = now,
                    UpdatedAt = now
                }).ToList()
            };

            await _programRepository.CreateWithCoursesAsync(program, cancellationToken);
            await _cache.RemoveAsync(CacheKeys.ProgramsAll, cancellationToken);

            return ServiceReturn<ProgramDto>.Ok(
                MapProgramToDto(program),
                "Successfully created program!",
                CoreConstant.RESPONSE_CREATED);
        }

        public async Task<ServiceReturn<List<ProgramDto>>> GetAllProgramsAsync(CancellationToken cancellationToken = default)
        {
            var cached = await _cache.GetAsync<List<ProgramDto>>(CacheKeys.ProgramsAll, cancellationToken);
            if (cached is not null)
            {
                return ServiceReturn<List<ProgramDto>>.Ok(cached, "Successfully found programs!");
            }

            var programs = await _programRepository.GetAllWithCoursesAsync(cancellationToken);
            var result = programs.Select(MapProgramToDto).ToList();

            await _cache.SetAsync(CacheKeys.ProgramsAll, result, CacheTtl, cancellationToken);

            return ServiceReturn<List<ProgramDto>>.Ok(result, "Successfully found programs!");
        }

        public async Task<ServiceReturn<CourseDto>> UpdateCourseFeeAsync(long courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null || !request.Fee.HasValue || request.Fee.Value < 0)
            {
                return ServiceReturn<CourseDto>.Fail(CoreConstant.RESPONSE_ERROR, "Course fee must be a non-negative integer.");
            }

            var course = await _programRepository.GetCourseByIdAsync(courseId, cancellationToken);
            if (course is null)
            {
                return ServiceReturn<CourseDto>.Fail(CoreConstant.RESPONSE_NOT_FOUND, $"Course with ID {courseId} was not found.");
            }

            course.Fee = request.Fee.Value;
            course.UpdatedAt = DateTime.UtcNow;

            await _programRepository.UpdateCourseAsync(course, cancellationToken);
            await _cache.RemoveAsync(CacheKeys.ProgramsAll, cancellationToken);

            return ServiceReturn<CourseDto>.Ok(MapCourseToDto(course), "Successfully updated course fee!");
        }

        private static ProgramDto MapProgramToDto(Models.Entities.Program program) => new()
        {
            Id = program.Id,
            Name = program.Name,
            CreatedAt = program.CreatedAt,
            Courses = program.Courses
                .OrderBy(c => c.Id)
                .Select(MapCourseToDto)
                .ToList()
        };

        private static CourseDto MapCourseToDto(Course course) => new()
        {
            Id = course.Id,
            ProgramId = course.ProgramId,
            Name = course.Name,
            Fee = course.Fee,
            CreatedAt = course.CreatedAt,
            UpdatedAt = course.UpdatedAt
        };
    }
}
