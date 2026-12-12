using System;

namespace backend.Models.DTOs
{
    public class CollectPaymentRequest
    {
        public long BranchId { get; set; }
        public int Amount { get; set; }
        public DateTimeOffset? ReceivedAt { get; set; }
    }

    public class ReversePaymentRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class PaymentReversalDto
    {
        public long Id { get; set; }
        public long PaymentId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public int Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime ReversedAt { get; set; }
    }

    public sealed record IdempotentResult<T>(
        int StatusCode,
        T? Payload,
        string? CachedBodyJson = null);
}
