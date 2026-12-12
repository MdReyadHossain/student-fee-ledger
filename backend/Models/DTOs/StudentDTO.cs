using System;
using System.Collections.Generic;

namespace backend.Models.DTOs
{
    public class EnrollStudentRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public long BranchId { get; set; }
        public long ProgramId { get; set; }
        public List<long> CourseIds { get; set; } = new();
        public decimal DiscountPercent { get; set; }
    }

    public class StudentCourseBreakdownDto
    {
        public long CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public int Fee { get; set; }
        public int Discount { get; set; }
        public int Payable { get; set; }
    }

    public class PaymentReversalInfoDto
    {
        public long Id { get; set; }
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime ReversedAt { get; set; }
    }

    public class StudentPaymentDto
    {
        public long Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public int Amount { get; set; }
        public DateTime ReceivedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReversed { get; set; }
        public PaymentReversalInfoDto? Reversal { get; set; }
    }

    public class StudentSummaryDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public long ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public int TotalFee { get; set; }
        public int TotalDiscount { get; set; }
        public int TotalPayable { get; set; }
        public int TotalPaid { get; set; }
        public int Due { get; set; }
        public DateTime EnrolledAt { get; set; }
    }

    public class StudentDetailDto : StudentSummaryDto
    {
        public List<StudentCourseBreakdownDto> Courses { get; set; } = new();
        public List<StudentPaymentDto> Payments { get; set; } = new();
    }
}
