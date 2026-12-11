namespace backend_asp_template.Models.Entities
{
    public class BranchReceiptCounter
    {
        public long BranchId { get; set; }
        public long LastSequence { get; set; }

        public virtual Branch Branch { get; set; } = null!;
    }
}
