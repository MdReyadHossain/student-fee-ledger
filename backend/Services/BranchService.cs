using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    public class BranchService : IBranchService
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);
        private static readonly Regex ThreeDigitCodeRegex = new(@"^[0-9]{3}$", RegexOptions.Compiled);

        private readonly AppDbContext _db;
        private readonly ICacheService _cache;

        public BranchService(AppDbContext db, ICacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<BranchDto> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new BadRequestException("Request body is required.");
            }

            var name = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BadRequestException("Branch name is required.", new Dictionary<string, string[]>
                {
                    ["name"] = new[] { "Branch name is required." }
                });
            }

            if (name.Length > 150)
            {
                throw new BadRequestException("Branch name cannot exceed 150 characters.", new Dictionary<string, string[]>
                {
                    ["name"] = new[] { "Branch name cannot exceed 150 characters." }
                });
            }

            string code;
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                code = request.Code.Trim();
                if (!ThreeDigitCodeRegex.IsMatch(code))
                {
                    throw new BadRequestException("Branch code must be a 3-digit numeric string (e.g., 001).", new Dictionary<string, string[]>
                    {
                        ["code"] = new[] { "Branch code must be exactly 3 digits (000-999)." }
                    });
                }
            }
            else
            {
                code = await GenerateNextBranchCodeAsync(cancellationToken);
            }

            var nameExists = await _db.Branches
                .AnyAsync(b => b.Name.ToLower() == name.ToLower(), cancellationToken);
            if (nameExists)
            {
                throw new ConflictException($"A branch with name '{name}' already exists.");
            }

            var codeExists = await _db.Branches
                .AnyAsync(b => b.Code == code, cancellationToken);
            if (codeExists)
            {
                throw new ConflictException($"A branch with code '{code}' already exists.");
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            var branch = new Branch
            {
                Code = code,
                Name = name,
                CreatedAt = DateTime.UtcNow
            };

            _db.Branches.Add(branch);
            await _db.SaveChangesAsync(cancellationToken);

            var counter = new BranchReceiptCounter
            {
                BranchId = branch.Id,
                LastSequence = 0
            };

            _db.BranchReceiptCounters.Add(counter);
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            await _cache.RemoveAsync(CacheKeys.BranchesAll, cancellationToken);

            return MapToDto(branch);
        }

        public async Task<IReadOnlyList<BranchDto>> GetAllBranchesAsync(CancellationToken cancellationToken = default)
        {
            var cached = await _cache.GetAsync<List<BranchDto>>(CacheKeys.BranchesAll, cancellationToken);
            if (cached is not null)
            {
                return cached;
            }

            var branches = await _db.Branches
                .AsNoTracking()
                .OrderBy(b => b.Code)
                .Select(b => new BranchDto
                {
                    Id = b.Id,
                    Code = b.Code,
                    Name = b.Name,
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync(cancellationToken);

            await _cache.SetAsync(CacheKeys.BranchesAll, branches, CacheTtl, cancellationToken);

            return branches;
        }

        private async Task<string> GenerateNextBranchCodeAsync(CancellationToken cancellationToken)
        {
            var existingCodes = await _db.Branches
                .AsNoTracking()
                .Select(b => b.Code)
                .ToListAsync(cancellationToken);

            var maxNumeric = 0;
            foreach (var existing in existingCodes)
            {
                if (int.TryParse(existing, out var numeric) && numeric > maxNumeric)
                {
                    maxNumeric = numeric;
                }
            }

            var next = maxNumeric + 1;
            if (next > 999)
            {
                throw new UnprocessableEntityException("Maximum branch code limit (999) has been reached.");
            }

            return next.ToString("D3");
        }

        private static BranchDto MapToDto(Branch branch) => new()
        {
            Id = branch.Id,
            Code = branch.Code,
            Name = branch.Name,
            CreatedAt = branch.CreatedAt
        };
    }
}
