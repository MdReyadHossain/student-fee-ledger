using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.Models.Entities
{
    [Index(nameof(ReceiptNumber), IsUnique = true)]
    [Index(nameof(StudentId), Name = "idx_payments_student_id")]
    [Index(nameof(BranchId), nameof(ReceivedAt), Name = "idx_payments_branch_received_at")]
    public class Payment
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "char(10)")]
        [StringLength(10)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [ForeignKey(nameof(Student))]
        public long StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        [ForeignKey(nameof(Branch))]
        public long BranchId { get; set; }
        public virtual Branch Branch { get; set; } = null!;

        public int Amount { get; set; }

        public DateTime ReceivedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual PaymentReversal? Reversal { get; set; }
    }
}
