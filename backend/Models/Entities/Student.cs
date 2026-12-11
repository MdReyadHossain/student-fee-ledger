using System;
using System.Collections.Generic;

namespace backend_asp_template.Models.Entities
{
    public class Student
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public long EnrolledBranchId { get; set; }
        public long ProgramId { get; set; }
        public decimal DiscountPercent { get; set; }
        public int TotalFee { get; set; }
        public int TotalDiscount { get; set; }
        public int TotalPayable { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public virtual Branch EnrolledBranch { get; set; } = null!;
        public virtual Program Program { get; set; } = null!;
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
