using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Exceptions;
using backend.Helpers.Utils;
using backend.Interfaces.Repository;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using backend.Models.Entities;

namespace backend.Services
{
    public class PaymentService : IPaymentService
    {
        private const string PaymentOperation = "payment";
        private const string ReversalOperation = "reversal";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IPaymentRepository _paymentRepository;
        private readonly IIdempotencyService _idempotency;

        public PaymentService(IPaymentRepository paymentRepository, IIdempotencyService idempotency)
        {
            _paymentRepository = paymentRepository;
            _idempotency = idempotency;
        }

        public async Task<ServiceReturn<StudentPaymentDto>> CollectPaymentAsync(
            long studentId,
            CollectPaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return ServiceReturn<StudentPaymentDto>.Fail(CoreConstant.RESPONSE_ERROR, "Request body is required.");
            }

            if (studentId <= 0)
            {
                return ServiceReturn<StudentPaymentDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid student ID is required.");
            }

            if (request.BranchId <= 0)
            {
                return ServiceReturn<StudentPaymentDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid branch ID is required.");
            }

            if (request.Amount <= 0)
            {
                return ServiceReturn<StudentPaymentDto>.Fail(CoreConstant.RESPONSE_ERROR, "Payment amount must be a positive integer (BDT).");
            }

            DateTime receivedAtUtc;
            try
            {
                receivedAtUtc = DhakaTimeHelper.NormalizeAndValidateReceivedAt(request.ReceivedAt);
            }
            catch (BadRequestException ex)
            {
                return ServiceReturn<StudentPaymentDto>.Fail(CoreConstant.RESPONSE_ERROR, ex.Message);
            }

            var normalizedKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
            if (normalizedKey is not null)
            {
                var acquire = await _idempotency.TryAcquireAsync(PaymentOperation, normalizedKey, cancellationToken);
                if (!acquire.Acquired)
                {
                    if (acquire.IsInProgress)
                    {
                        return ServiceReturn<StudentPaymentDto>.Fail(
                            CoreConstant.RESPONSE_CONFLICT,
                            "A payment request with this Idempotency-Key is currently in progress.");
                    }

                    var cachedDto = acquire.CachedBodyJson is not null
                        ? JsonSerializer.Deserialize<StudentPaymentDto>(acquire.CachedBodyJson, JsonOptions)
                        : null;

                    return ServiceReturn<StudentPaymentDto>.Ok(
                        cachedDto!,
                        "Successfully retrieved cached payment!",
                        acquire.CachedStatusCode ?? CoreConstant.RESPONSE_CREATED);
                }
            }

            try
            {
                await using var tx = await _paymentRepository.BeginReadCommittedTransactionAsync(cancellationToken);

                var student = await _paymentRepository.LockStudentRowAsync(studentId, cancellationToken);
                if (student is null)
                {
                    await _idempotency.ReleaseAsync(PaymentOperation, normalizedKey ?? string.Empty, cancellationToken);
                    return ServiceReturn<StudentPaymentDto>.Fail(
                        CoreConstant.RESPONSE_NOT_FOUND,
                        $"Student with ID {studentId} was not found.");
                }

                var totalPaid = await _paymentRepository.GetNonReversedTotalPaidAsync(studentId, cancellationToken);
                var due = student.TotalPayable - totalPaid;

                if (request.Amount > due)
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(PaymentOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<StudentPaymentDto>.Fail(
                        CoreConstant.RESPONSE_UNPROCESSABLE,
                        $"Payment exceeds remaining due (Current Due: {due} BDT).");
                }

                // Deterministic lock ordering: Students locked first, then BranchReceiptCounters
                var counter = await _paymentRepository.LockBranchCounterRowAsync(request.BranchId, cancellationToken);
                var branch = await _paymentRepository.GetBranchByIdAsync(request.BranchId, cancellationToken);

                if (counter is null || branch is null)
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(PaymentOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<StudentPaymentDto>.Fail(
                        CoreConstant.RESPONSE_NOT_FOUND,
                        $"Branch with ID {request.BranchId} was not found.");
                }

                if (counter.LastSequence >= 9999999)
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(PaymentOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<StudentPaymentDto>.Fail(
                        CoreConstant.RESPONSE_UNPROCESSABLE,
                        "Receipt sequence limit reached for this branch.");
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

                await _paymentRepository.AddPaymentAsync(payment, cancellationToken);
                await _paymentRepository.SaveChangesAsync(cancellationToken);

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
                    await _idempotency.CompleteAsync(PaymentOperation, normalizedKey, CoreConstant.RESPONSE_CREATED, dto, cancellationToken);
                }

                return ServiceReturn<StudentPaymentDto>.Ok(
                    dto,
                    "Successfully collected payment!",
                    CoreConstant.RESPONSE_CREATED);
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

        public async Task<ServiceReturn<PaymentReversalDto>> ReversePaymentAsync(
            long paymentId,
            ReversePaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return ServiceReturn<PaymentReversalDto>.Fail(CoreConstant.RESPONSE_ERROR, "Request body is required.");
            }

            if (paymentId <= 0)
            {
                return ServiceReturn<PaymentReversalDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid payment ID is required.");
            }

            var reason = request.Reason?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(reason))
            {
                return ServiceReturn<PaymentReversalDto>.Fail(CoreConstant.RESPONSE_ERROR, "Reversal reason cannot be empty.");
            }

            var normalizedKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
            if (normalizedKey is not null)
            {
                var acquire = await _idempotency.TryAcquireAsync(ReversalOperation, normalizedKey, cancellationToken);
                if (!acquire.Acquired)
                {
                    if (acquire.IsInProgress)
                    {
                        return ServiceReturn<PaymentReversalDto>.Fail(
                            CoreConstant.RESPONSE_CONFLICT,
                            "A reversal request with this Idempotency-Key is currently in progress.");
                    }

                    var cachedDto = acquire.CachedBodyJson is not null
                        ? JsonSerializer.Deserialize<PaymentReversalDto>(acquire.CachedBodyJson, JsonOptions)
                        : null;

                    return ServiceReturn<PaymentReversalDto>.Ok(
                        cachedDto!,
                        "Successfully retrieved cached reversal!",
                        acquire.CachedStatusCode ?? CoreConstant.RESPONSE_CREATED);
                }
            }

            try
            {
                var paymentInfo = await _paymentRepository.GetPaymentWithBranchAsync(paymentId, cancellationToken);
                if (paymentInfo is null)
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(ReversalOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<PaymentReversalDto>.Fail(
                        CoreConstant.RESPONSE_NOT_FOUND,
                        $"Payment with ID {paymentId} was not found.");
                }

                await using var tx = await _paymentRepository.BeginReadCommittedTransactionAsync(cancellationToken);

                // Lock student row first to serialize concurrent payments & reversals for the same student
                var student = await _paymentRepository.LockStudentRowAsync(paymentInfo.StudentId, cancellationToken);
                if (student is null)
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(ReversalOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<PaymentReversalDto>.Fail(
                        CoreConstant.RESPONSE_NOT_FOUND,
                        $"Student with ID {paymentInfo.StudentId} was not found.");
                }

                if (await _paymentRepository.IsPaymentReversedAsync(paymentId, cancellationToken))
                {
                    if (normalizedKey is not null)
                    {
                        await _idempotency.ReleaseAsync(ReversalOperation, normalizedKey, cancellationToken);
                    }
                    return ServiceReturn<PaymentReversalDto>.Fail(
                        CoreConstant.RESPONSE_CONFLICT,
                        $"Payment {paymentId} has already been reversed.");
                }

                var reversal = new PaymentReversal
                {
                    PaymentId = paymentInfo.Id,
                    BranchId = paymentInfo.BranchId, // Always attributed to original payment's branch
                    Reason = reason,
                    ReversedAt = DateTime.UtcNow
                };

                await _paymentRepository.AddReversalAsync(reversal, cancellationToken);
                await _paymentRepository.SaveChangesAsync(cancellationToken);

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
                    await _idempotency.CompleteAsync(ReversalOperation, normalizedKey, CoreConstant.RESPONSE_CREATED, dto, cancellationToken);
                }

                return ServiceReturn<PaymentReversalDto>.Ok(
                    dto,
                    "Successfully reversed payment!",
                    CoreConstant.RESPONSE_CREATED);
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
    }
}
