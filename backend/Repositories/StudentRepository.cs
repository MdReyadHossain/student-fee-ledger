using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Interfaces.Repository;
using backend.Models;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _db;

        public StudentRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<bool> ExistsByMobileAndProgramAsync(string mobile, long programId, CancellationToken cancellationToken = default)
        {
            return _db.Students
                .AsNoTracking()
                .AnyAsync(s => s.Mobile == mobile && s.ProgramId == programId, cancellationToken);
        }

        public async Task<Student> CreateEnrollmentAsync(Student student, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            _db.Students.Add(student);
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return student;
        }

        public async Task<WithPagination<Student>> GetPaginatedStudentsAsync(
            int page,
            int perPage,
            string? searchKey,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Students
                .AsNoTracking()
                .Include(s => s.EnrolledBranch)
                .Include(s => s.Program)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Reversal)
                .AsQueryable();

            var term = searchKey?.Trim();
            if (!string.IsNullOrWhiteSpace(term))
            {
                var lowerTerm = term.ToLower();
                query = query.Where(s =>
                    s.Name.ToLower().Contains(lowerTerm) ||
                    s.Mobile.ToLower().Contains(lowerTerm));
            }

            var count = await query.CountAsync(cancellationToken);
            var rows = await query
                .OrderByDescending(s => s.Id)
                .Skip((page - 1) * perPage)
                .Take(perPage)
                .ToListAsync(cancellationToken);

            return new WithPagination<Student>
            {
                Rows = rows,
                Count = count,
                Page = page,
                PerPage = perPage,
                Pages = (int)Math.Ceiling(count / (double)perPage)
            };
        }

        public Task<Student?> GetByIdWithDetailsAsync(long studentId, CancellationToken cancellationToken = default)
        {
            return _db.Students
                .AsNoTracking()
                .Include(s => s.EnrolledBranch)
                .Include(s => s.Program)
                .Include(s => s.StudentCourses)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Branch)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Reversal)
                        .ThenInclude(r => r!.Branch)
                .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        }
    }
}
