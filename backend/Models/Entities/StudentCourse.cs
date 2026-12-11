namespace backend_asp_template.Models.Entities
{
    public class StudentCourse
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public long CourseId { get; set; }
        public string CourseNameSnapshot { get; set; } = string.Empty;
        public int FeeSnapshot { get; set; }
        public int DiscountAmount { get; set; }
        public int PayableAmount { get; set; }

        public virtual Student Student { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
