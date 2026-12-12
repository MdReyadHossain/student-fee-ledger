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
    public class BranchRepository : IBranchRepository
    {
        private readonly AppDbContext _db;

        public BranchRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var lower = name.ToLower();
            return _db.Branches.AnyAsync(b => b.Name.ToLower() == lower, cancellationToken);
        }

        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return _db.Branches.AnyAsync(b => b.Code == code, cancellationToken);
        }

        public Task<List<string>> GetAllCodesAsync(CancellationToken cancellationToken = default)
        {
            return _db.Branches
                .AsNoTracking()
                .Select(b => b.Code)
                .ToListAsync(cancellationToken);
        }

        public Task<List<Branch>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _db.Branches
                .AsNoTracking()
                .OrderBy(b => b.Code)
                .ToListAsync(cancellationToken);
        }

        public Task<Branch?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return _db.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        }

        public async Task<Branch> CreateWithCounterAsync(Branch branch, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            _db.Branches.Add(branch);
            await _db.SaveChangesAsync(cancellationToken);

            _db.BranchReceiptCounters.Add(new BranchReceiptCounter
            {
                BranchId = branch.Id,
                LastSequence = 0
            });
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return branch;
        }
    }
}
