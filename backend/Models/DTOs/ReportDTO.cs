using System;
using System.Collections.Generic;

namespace backend.Models.DTOs
{
    public class DailyCollectionPaymentItemDto
    {
        public long PaymentId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentMobile { get; set; } = string.Empty;
        public int Amount { get; set; }
        public DateTime ReceivedAt { get; set; }
        public bool IsReversed { get; set; }
    }

    public class DailyCollectionReversalItemDto
    {
        public long ReversalId { get; set; }
        public long PaymentId { get; set; }
        public string OriginalReceiptNumber { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentMobile { get; set; } = string.Empty;
        public int Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime ReversedAt { get; set; }
    }

    public class DailyCollectionReportDto
    {
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public int TotalCollected { get; set; }
        public int TotalReversed { get; set; }
        public int NetCollection { get; set; }
        public List<DailyCollectionPaymentItemDto> Payments { get; set; } = new();
        public List<DailyCollectionReversalItemDto> Reversals { get; set; } = new();
    }

    public class ProgramDueSummaryDto
    {
        public long ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int StudentsWithDue { get; set; }
        public int TotalPayable { get; set; }
        public int TotalPaid { get; set; }
        public int TotalDue { get; set; }
    }

    public class BranchDueReportDto
    {
        public long BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int StudentsWithDue { get; set; }
        public int GrandTotalPayable { get; set; }
        public int GrandTotalPaid { get; set; }
        public int GrandTotalDue { get; set; }
        public List<ProgramDueSummaryDto> Programs { get; set; } = new();
    }
}
