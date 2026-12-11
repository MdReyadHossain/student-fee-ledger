using System;

namespace backend_asp_template.Models.Entities
{
    public class Payment
    {
        public long Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public long BranchId { get; set; }
        public int Amount { get; set; }
        public DateTime ReceivedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Student Student { get; set; } = null!;
        public virtual Branch Branch { get; set; } = null!;
        public virtual PaymentReversal? Reversal { get; set; }
    }
}
