using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.Models.Entities
{
    [Index(nameof(Mobile), nameof(ProgramId), IsUnique = true)]
    [Index(nameof(Name), Name = "idx_students_name")]
    [Index(nameof(Mobile), Name = "idx_students_mobile")]
    [Index(nameof(EnrolledBranchId), Name = "idx_students_enrolled_branch")]
    public class Student
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Mobile { get; set; } = string.Empty;

        [ForeignKey(nameof(EnrolledBranch))]
        public long EnrolledBranchId { get; set; }
        public virtual Branch EnrolledBranch { get; set; } = null!;

        [ForeignKey(nameof(Program))]
        public long ProgramId { get; set; }
        public virtual Program Program { get; set; } = null!;

        [Precision(5, 2)]
        public decimal DiscountPercent { get; set; }

        public int TotalFee { get; set; }

        public int TotalDiscount { get; set; }

        public int TotalPayable { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
