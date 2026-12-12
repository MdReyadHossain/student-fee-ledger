using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Repository;
using backend.Models;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class ProgramRepository : IProgramRepository
    {
        private readonly AppDbContext _db;

        public ProgramRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var lower = name.ToLower();
            return _db.Programs.AnyAsync(p => p.Name.ToLower() == lower, cancellationToken);
        }

        public Task<Models.Entities.Program?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return _db.Programs
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public Task<List<Models.Entities.Program>> GetAllWithCoursesAsync(CancellationToken cancellationToken = default)
        {
            return _db.Programs
                .AsNoTracking()
                .Include(p => p.Courses)
                .OrderBy(p => p.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Models.Entities.Program> CreateWithCoursesAsync(Models.Entities.Program program, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            _db.Programs.Add(program);
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return program;
        }

        public Task<List<Course>> GetCoursesByIdsAsync(IReadOnlyList<long> courseIds, CancellationToken cancellationToken = default)
        {
            return _db.Courses
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<Course?> GetCourseByIdAsync(long courseId, CancellationToken cancellationToken = default)
        {
            return _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        }

        public async Task UpdateCourseAsync(Course course, CancellationToken cancellationToken = default)
        {
            _db.Courses.Update(course);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
