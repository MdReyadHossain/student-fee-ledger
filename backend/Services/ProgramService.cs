using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Exceptions;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Services
{
    public class ProgramService : IProgramService
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

        private readonly AppDbContext _db;
        private readonly ICacheService _cache;

        public ProgramService(AppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<ProgramDto> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new BadRequestException("Request body is required.");
            }

            var programName = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(programName))
            {
                throw new BadRequestException("Program name is required.", new Dictionary<string, string[]>
                {
                    ["name"] = new[] { "Program name is required." }
                });
            }

            if (programName.Length > 200)
            {
                throw new BadRequestException("Program name cannot exceed 200 characters.", new Dictionary<string, string[]>
                {
                    ["name"] = new[] { "Program name cannot exceed 200 characters." }
                });
            }

            if (request.Courses is null || request.Courses.Count == 0)
            {
                throw new BadRequestException("At least one course is required.", new Dictionary<string, string[]>
                {
                    ["courses"] = new[] { "A program must include at least one course." }
                });
            }

            var seenCourseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var normalizedCourses = new List<(string Name, int Fee)>(request.Courses.Count);

            for (var i = 0; i < request.Courses.Count; i++)
            {
                var item = request.Courses[i];
                var courseName = item?.Name?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(courseName))
                {
                    throw new BadRequestException($"Course #{i + 1} name is required.", new Dictionary<string, string[]>
                    {
                        [$"courses[{i}].name"] = new[] { "Course name is required." }
                    });
                }

                if (courseName.Length > 200)
                {
                    throw new BadRequestException($"Course #{i + 1} name cannot exceed 200 characters.", new Dictionary<string, string[]>
                    {
                        [$"courses[{i}].name"] = new[] { "Course name cannot exceed 200 characters." }
                    });
                }

                if (!seenCourseNames.Add(courseName))
                {
                    throw new BadRequestException($"Duplicate course name '{courseName}' in the same program.", new Dictionary<string, string[]>
                    {
                        [$"courses[{i}].name"] = new[] { $"Duplicate course name '{courseName}'." }
                    });
                }

                if (!item!.Fee.HasValue || item.Fee.Value < 0)
                {
                    throw new BadRequestException($"Course '{courseName}' must have a non-negative integer fee.", new Dictionary<string, string[]>
                    {
                        [$"courses[{i}].fee"] = new[] { "Fee must be a non-negative integer (BDT)." }
                    });
                }

                normalizedCourses.Add((courseName, item.Fee.Value));
            }

            var programExists = await _db.Programs
                .AnyAsync(p => p.Name.ToLower() == programName.ToLower(), cancellationToken);
            if (programExists)
            {
                throw new ConflictException($"A program with name '{programName}' already exists.");
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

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

            _db.Programs.Add(program);
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            await _cache.RemoveAsync(CacheKeys.ProgramsAll, cancellationToken);

            return MapProgramToDto(program);
        }

        public async Task<IReadOnlyList<ProgramDto>> GetAllProgramsAsync(CancellationToken cancellationToken = default)
        {
            var cached = await _cache.GetAsync<List<ProgramDto>>(CacheKeys.ProgramsAll, cancellationToken);
            if (cached is not null)
            {
                return cached;
            }

            var programs = await _db.Programs
                .AsNoTracking()
                .Include(p => p.Courses)
                .OrderBy(p => p.Id)
                .ToListAsync(cancellationToken);

            var result = programs.Select(MapProgramToDto).ToList();

            await _cache.SetAsync(CacheKeys.ProgramsAll, result, CacheTtl, cancellationToken);

            return result;
        }

        public async Task<CourseDto> UpdateCourseFeeAsync(long courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null || !request.Fee.HasValue || request.Fee.Value < 0)
            {
                throw new BadRequestException("Course fee must be a non-negative integer.", new Dictionary<string, string[]>
                {
                    ["fee"] = new[] { "Fee must be a non-negative integer (BDT)." }
                });
            }

            var course = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);

            if (course is null)
            {
                throw new NotFoundException($"Course with ID {courseId} was not found.");
            }

            course.Fee = request.Fee.Value;
            course.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            await _cache.RemoveAsync(CacheKeys.ProgramsAll, cancellationToken);

            return MapCourseToDto(course);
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
