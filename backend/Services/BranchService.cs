using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    public class BranchService : IBranchService
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);
        private static readonly Regex ThreeDigitCodeRegex = new(@"^[0-9]{3}$", RegexOptions.Compiled);

        private readonly IBranchRepository _branchRepository;
        private readonly ICacheService _cache;

        public BranchService(IBranchRepository branchRepository, ICacheService cache)
        {
            _branchRepository = branchRepository;
            _cache = cache;
        }

        public async Task<ServiceReturn<BranchDto>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_ERROR, "Request body is required.");
            }

            var name = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_ERROR, "Branch name is required.");
            }

            if (name.Length > 150)
            {
                return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_ERROR, "Branch name cannot exceed 150 characters.");
            }

            string code;
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                code = request.Code.Trim();
                if (!ThreeDigitCodeRegex.IsMatch(code))
                {
                    return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_ERROR, "Branch code must be a 3-digit numeric string (e.g., 001).");
                }
            }
            else
            {
                var nextCode = await GenerateNextBranchCodeAsync(cancellationToken);
                if (nextCode is null)
                {
                    return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_UNPROCESSABLE, "Maximum branch code limit (999) has been reached.");
                }
                code = nextCode;
            }

            if (await _branchRepository.ExistsByNameAsync(name, cancellationToken))
            {
                return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_CONFLICT, $"A branch with name '{name}' already exists.");
            }

            if (await _branchRepository.ExistsByCodeAsync(code, cancellationToken))
            {
                return ServiceReturn<BranchDto>.Fail(CoreConstant.RESPONSE_CONFLICT, $"A branch with code '{code}' already exists.");
            }

            var branch = new Branch
            {
                Code = code,
                Name = name,
                CreatedAt = DateTime.UtcNow
            };

            await _branchRepository.CreateWithCounterAsync(branch, cancellationToken);
            await _cache.RemoveAsync(CacheKeys.BranchesAll, cancellationToken);

            return ServiceReturn<BranchDto>.Ok(
                MapToDto(branch),
                "Successfully created branch!",
                CoreConstant.RESPONSE_CREATED);
        }

        public async Task<ServiceReturn<List<BranchDto>>> GetAllBranchesAsync(CancellationToken cancellationToken = default)
        {
            var cached = await _cache.GetAsync<List<BranchDto>>(CacheKeys.BranchesAll, cancellationToken);
            if (cached is not null)
            {
                return ServiceReturn<List<BranchDto>>.Ok(cached, "Successfully found branches!");
            }

            var entities = await _branchRepository.GetAllAsync(cancellationToken);
            var branches = entities.Select(MapToDto).ToList();

            await _cache.SetAsync(CacheKeys.BranchesAll, branches, CacheTtl, cancellationToken);

            return ServiceReturn<List<BranchDto>>.Ok(branches, "Successfully found branches!");
        }

        private async Task<string?> GenerateNextBranchCodeAsync(CancellationToken cancellationToken)
        {
            var existingCodes = await _branchRepository.GetAllCodesAsync(cancellationToken);

            var maxNumeric = 0;
            foreach (var existing in existingCodes)
            {
                if (int.TryParse(existing, out var numeric) && numeric > maxNumeric)
                {
                    maxNumeric = numeric;
                }
            }

            var next = maxNumeric + 1;
            return next > 999 ? null : next.ToString("D3");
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
