using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models.Entities
{
    public class BranchReceiptCounter
    {
        [Key]
        [ForeignKey(nameof(Branch))]
        public long BranchId { get; set; }
        public virtual Branch Branch { get; set; } = null!;

        public long LastSequence { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
