using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.Models.Entities
{
    [Index(nameof(PaymentId), IsUnique = true)]
    [Index(nameof(BranchId), nameof(ReversedAt), Name = "idx_reversals_branch_reversed_at")]
    public class PaymentReversal
    {
        [Key]
        public long Id { get; set; }

        [ForeignKey(nameof(Payment))]
        public long PaymentId { get; set; }
        public virtual Payment Payment { get; set; } = null!;

        [ForeignKey(nameof(Branch))]
        public long BranchId { get; set; }
        public virtual Branch Branch { get; set; } = null!;

        [Required]
        public string Reason { get; set; } = string.Empty;

        public DateTime ReversedAt { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
