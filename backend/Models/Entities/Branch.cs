using System;
using System.Collections.Generic;

namespace backend_asp_template.Models.Entities
{
    public class Branch
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual BranchReceiptCounter? ReceiptCounter { get; set; }
        public virtual ICollection<Student> EnrolledStudents { get; set; } = new List<Student>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<PaymentReversal> PaymentReversals { get; set; } = new List<PaymentReversal>();
    }
}
