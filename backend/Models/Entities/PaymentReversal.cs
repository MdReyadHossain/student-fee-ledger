using System;

namespace backend_asp_template.Models.Entities
{
    public class PaymentReversal
    {
        public long Id { get; set; }
        public long PaymentId { get; set; }
        public long BranchId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime ReversedAt { get; set; } = DateTime.UtcNow;

        public virtual Payment Payment { get; set; } = null!;
        public virtual Branch Branch { get; set; } = null!;
    }
}
