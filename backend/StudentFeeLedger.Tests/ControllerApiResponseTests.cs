using backend.Controllers;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace StudentFeeLedger.Tests;

public class ControllerApiResponseTests
{
    private sealed class StubBranchService : IBranchService
    {
        private readonly bool _throwOnGet;
        public StubBranchService(bool throwOnGet = false) => _throwOnGet = throwOnGet;

        public Task<ServiceReturn<BranchDto>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<BranchDto>.Ok(new BranchDto { Id = 1, Code = "001", Name = request.Name }, "Created", 201));

        public Task<ServiceReturn<List<BranchDto>>> GetAllBranchesAsync(CancellationToken cancellationToken = default)
        {
            if (_throwOnGet) throw new InvalidOperationException("Boom");
            return Task.FromResult(ServiceReturn<List<BranchDto>>.Ok(new List<BranchDto>(), "Successfully found branches!"));
        }
    }

    private sealed class StubStudentService : IStudentService
    {
        public Task<ServiceReturn<StudentDetailDto>> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<StudentDetailDto>.Fail(409, "Already enrolled"));

        public Task<ServiceReturn<WithPagination<StudentSummaryDto>>> GetAllStudentsAsync(int page = 1, int perPage = 10, string? searchKey = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<WithPagination<StudentSummaryDto>>.Ok(new WithPagination<StudentSummaryDto>
            {
                Rows = new List<StudentSummaryDto>(),
                Count = 0,
                Page = page,
                PerPage = perPage,
                Pages = 0
            }, "Successfully found data"));

        public Task<ServiceReturn<StudentDetailDto>> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<StudentDetailDto>.Fail(404, "Student not found"));
    }

    private sealed class StubReportService : IReportService
    {
        public Task<ServiceReturn<DailyCollectionReportDto>> GetDailyCollectionAsync(long branchId, string? date, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<DailyCollectionReportDto>.Ok(new DailyCollectionReportDto { BranchId = branchId, Date = date ?? "2026-12-12" }, "Ok"));

        public Task<ServiceReturn<BranchDueReportDto>> GetBranchDueReportAsync(long branchId, CancellationToken cancellationToken = default) =>
            Task.FromResult(ServiceReturn<BranchDueReportDto>.Ok(new BranchDueReportDto { BranchId = branchId }, "Ok"));
    }

    [Fact]
    public async Task BranchesController_WrapsSuccessInApiResponseAndCatchesExceptionsAs500()
    {
        var okController = new BranchesController(new StubBranchService(), new StubReportService());
        var createRes = await okController.CreateBranch(new CreateBranchRequest { Name = "Dhaka" }, CancellationToken.None) as ObjectResult;

        Assert.NotNull(createRes);
        Assert.Equal(201, createRes!.StatusCode);
        var payload = Assert.IsType<ApiResponse<BranchDto>>(createRes.Value);
        Assert.True(payload.Status);
        Assert.Equal(201, payload.Code);
        Assert.Equal("Dhaka", payload.Data.Name);

        var errController = new BranchesController(new StubBranchService(throwOnGet: true), new StubReportService());
        var errRes = await errController.GetAllBranches(CancellationToken.None) as ObjectResult;
        Assert.NotNull(errRes);
        Assert.Equal(500, errRes!.StatusCode);
        var errPayload = Assert.IsType<ApiResponse<List<BranchDto>>>(errRes.Value);
        Assert.False(errPayload.Status);
        Assert.Equal(500, errPayload.Code);
    }

    [Fact]
    public async Task StudentsController_ReturnsWithPaginationEnvelopeAndPropagatesFailureStatusCode()
    {
        var controller = new StudentsController(new StubStudentService());

        var listRes = await controller.GetAllStudents(1, 10, "", "", CancellationToken.None) as ObjectResult;
        Assert.NotNull(listRes);
        Assert.Equal(200, listRes!.StatusCode);
        var listPayload = Assert.IsType<ApiResponse<WithPagination<StudentSummaryDto>>>(listRes.Value);
        Assert.True(listPayload.Status);
        Assert.Equal("Successfully found data", listPayload.Message);
        Assert.Equal(1, listPayload.Data.Page);
        Assert.Equal(10, listPayload.Data.PerPage);

        var conflictRes = await controller.EnrollStudent(new EnrollStudentRequest(), CancellationToken.None) as ObjectResult;
        Assert.NotNull(conflictRes);
        Assert.Equal(409, conflictRes!.StatusCode);
        var conflictPayload = Assert.IsType<ApiResponse<StudentDetailDto>>(conflictRes.Value);
        Assert.False(conflictPayload.Status);
        Assert.Equal(409, conflictPayload.Code);
    }
}
