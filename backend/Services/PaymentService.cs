using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Exceptions;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Services
{
    public class PaymentService : IPaymentService
    {
        private const string PaymentOperation = "payment";
        private const string ReversalOperation = "reversal";

        private readonly AppDbContext _db;
        private readonly IIdempotencyService _idempotency;

        public PaymentService(AppDbContext db, IIdempotencyService idempotency)
        {
            _db = db;
            _idempotency = idempotency;
        }

        public async Task<IdempotentResult<StudentPaymentDto>> CollectPaymentAsync(
            long studentId,
            CollectPaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new BadRequestException("Request body is required.");
            }

            var validationErrors = new Dictionary<string, string[]>();
            if (studentId <= 0)
            {
                validationErrors["studentId"] = new[] { "Valid student ID is required." };
            }

            if (request.BranchId <= 0)
            {
                validationErrors["branchId"] = new[] { "Valid branch ID is required." };
            }

            if (request.Amount <= 0)
            {
                validationErrors["amount"] = new[] { "Payment amount must be a positive integer (BDT)." };
            }

            if (validationErrors.Count > 0)
            {
                throw new BadRequestException("Payment validation failed.", validationErrors);
            }

            var receivedAtUtc = DhakaTimeHelper.NormalizeAndValidateReceivedAt(request.ReceivedAt);

            var normalizedKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
            if (normalizedKey is not null)
            {
                var acquire = await _idempotency.TryAcquireAsync(PaymentOperation, normalizedKey, cancellationToken);
                if (!acquire.Acquired)
                {
                    if (acquire.IsInProgress)
                    {
                        throw new ConflictException("A payment request with this Idempotency-Key is currently in progress.");
                    }

                    return new IdempotentResult<StudentPaymentDto>(
                        acquire.CachedStatusCode ?? 201,
                        default,
                        acquire.CachedBodyJson);
                }
            }

            try
            {
                await using var tx = await BeginReadCommittedTransactionAsync(cancellationToken);

                var student = await LockStudentRowAsync(studentId, cancellationToken);
                if (student is null)
                {
                    throw new NotFoundException($"Student with ID {studentId} was not found.");
                }

                var totalPaid = await _db.Payments
                    .Where(p => p.StudentId == studentId && p.Reversal == null)
                    .SumAsync(p => (int?)p.Amount, cancellationToken) ?? 0;

                var due = student.TotalPayable - totalPaid;
                if (request.Amount > due)
                {
                    throw new UnprocessableEntityException(
                        $"Payment exceeds remaining due (Current Due: {due} BDT).");
                }

                // Deterministic lock ordering: Students locked first, then BranchReceiptCounters
                var counter = await LockBranchCounterRowAsync(request.BranchId, cancellationToken);
                if (counter is null)
                {
                    throw new NotFoundException($"Branch with ID {request.BranchId} was not found.");
                }

                var branch = await _db.Branches
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken);
                if (branch is null)
                {
                    throw new NotFoundException($"Branch with ID {request.BranchId} was not found.");
                }

                if (counter.LastSequence >= 9999999)
                {
                    throw new UnprocessableEntityException("Receipt sequence limit reached for this branch.");
                }

                counter.LastSequence += 1;
                var receiptNumber = $"{branch.Code}{counter.LastSequence:D7}";

                var payment = new Payment
                {
                    ReceiptNumber = receiptNumber,
                    StudentId = studentId,
                    BranchId = request.BranchId,
                    Amount = request.Amount,
                    ReceivedAt = receivedAtUtc
                };

                _db.Payments.Add(payment);
                await _db.SaveChangesAsync(cancellationToken);

                await tx.CommitAsync(cancellationToken);

                var dto = new StudentPaymentDto
                {
                    Id = payment.Id,
                    ReceiptNumber = payment.ReceiptNumber,
                    StudentId = payment.StudentId,
                    BranchId = payment.BranchId,
                    BranchName = branch.Name,
                    Amount = payment.Amount,
                    ReceivedAt = payment.ReceivedAt,
                    CreatedAt = payment.CreatedAt,
                    IsReversed = false,
                    Reversal = null
                };

                if (normalizedKey is not null)
                {
                    await _idempotency.CompleteAsync(PaymentOperation, normalizedKey, 201, dto, cancellationToken);
                }

                return new IdempotentResult<StudentPaymentDto>(201, dto);
            }
            catch
            {
                if (normalizedKey is not null)
                {
                    await _idempotency.ReleaseAsync(PaymentOperation, normalizedKey, cancellationToken);
                }

                throw;
            }
        }

        public async Task<IdempotentResult<PaymentReversalDto>> ReversePaymentAsync(
            long paymentId,
            ReversePaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new BadRequestException("Request body is required.");
            }

            var reason = request.Reason?.Trim() ?? string.Empty;
            if (paymentId <= 0)
            {
                throw new BadRequestException("Valid payment ID is required.", new Dictionary<string, string[]>
                {
                    ["paymentId"] = new[] { "Valid payment ID is required." }
                });
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new BadRequestException("Reversal reason is required.", new Dictionary<string, string[]>
                {
                    ["reason"] = new[] { "Reversal reason cannot be empty." }
                });
            }

            var normalizedKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
            if (normalizedKey is not null)
            {
                var acquire = await _idempotency.TryAcquireAsync(ReversalOperation, normalizedKey, cancellationToken);
                if (!acquire.Acquired)
                {
                    if (acquire.IsInProgress)
                    {
                        throw new ConflictException("A reversal request with this Idempotency-Key is currently in progress.");
                    }

                    return new IdempotentResult<PaymentReversalDto>(
                        acquire.CachedStatusCode ?? 201,
                        default,
                        acquire.CachedBodyJson);
                }
            }

            try
            {
                var paymentInfo = await _db.Payments
                    .AsNoTracking()
                    .Include(p => p.Branch)
                    .FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken);

                if (paymentInfo is null)
                {
                    throw new NotFoundException($"Payment with ID {paymentId} was not found.");
                }

                await using var tx = await BeginReadCommittedTransactionAsync(cancellationToken);

                // Lock student row first to serialize concurrent payments & reversals for the same student
                var student = await LockStudentRowAsync(paymentInfo.StudentId, cancellationToken);
                if (student is null)
                {
                    throw new NotFoundException($"Student with ID {paymentInfo.StudentId} was not found.");
                }

                var alreadyReversed = await _db.PaymentReversals
                    .AnyAsync(pr => pr.PaymentId == paymentId, cancellationToken);
                if (alreadyReversed)
                {
                    throw new ConflictException($"Payment {paymentId} has already been reversed.");
                }

                var reversal = new PaymentReversal
                {
                    PaymentId = paymentInfo.Id,
                    BranchId = paymentInfo.BranchId, // Always attributed to original payment's branch
                    Reason = reason,
                    ReversedAt = DateTime.UtcNow
                };

                _db.PaymentReversals.Add(reversal);
                await _db.SaveChangesAsync(cancellationToken);

                await tx.CommitAsync(cancellationToken);

                var dto = new PaymentReversalDto
                {
                    Id = reversal.Id,
                    PaymentId = reversal.PaymentId,
                    ReceiptNumber = paymentInfo.ReceiptNumber,
                    StudentId = paymentInfo.StudentId,
                    BranchId = reversal.BranchId,
                    BranchName = paymentInfo.Branch.Name,
                    Amount = paymentInfo.Amount,
                    Reason = reversal.Reason,
                    ReversedAt = reversal.ReversedAt
                };

                if (normalizedKey is not null)
                {
                    await _idempotency.CompleteAsync(ReversalOperation, normalizedKey, 201, dto, cancellationToken);
                }

                return new IdempotentResult<PaymentReversalDto>(201, dto);
            }
            catch
            {
                if (normalizedKey is not null)
                {
                    await _idempotency.ReleaseAsync(ReversalOperation, normalizedKey, cancellationToken);
                }

                throw;
            }
        }

        private Task<IDbContextTransaction> BeginReadCommittedTransactionAsync(CancellationToken cancellationToken)
        {
            if (_db.Database.IsRelational())
            {
                return _db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
            }

            return _db.Database.BeginTransactionAsync(cancellationToken);
        }

        private Task<Student?> LockStudentRowAsync(long studentId, CancellationToken cancellationToken)
        {
            if (_db.Database.IsRelational())
            {
                return _db.Students
                    .FromSqlInterpolated($"SELECT * FROM \"Students\" WHERE \"Id\" = {studentId} FOR UPDATE")
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return _db.Students.FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        }

        private Task<BranchReceiptCounter?> LockBranchCounterRowAsync(long branchId, CancellationToken cancellationToken)
        {
            if (_db.Database.IsRelational())
            {
                return _db.BranchReceiptCounters
                    .FromSqlInterpolated($"SELECT * FROM \"BranchReceiptCounters\" WHERE \"BranchId\" = {branchId} FOR UPDATE")
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return _db.BranchReceiptCounters.FirstOrDefaultAsync(c => c.BranchId == branchId, cancellationToken);
        }
    }
}
