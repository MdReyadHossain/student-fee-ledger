using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace backend.Models.Entities
{
    [Index(nameof(StudentId), nameof(CourseId), IsUnique = true)]
    public class StudentCourse
    {
        [Key]
        public long Id { get; set; }

        [ForeignKey(nameof(Student))]
        public long StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        [ForeignKey(nameof(Course))]
        public long CourseId { get; set; }
        public virtual Course Course { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string CourseNameSnapshot { get; set; } = string.Empty;

        public int FeeSnapshot { get; set; }

        public int DiscountAmount { get; set; }

        public int PayableAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
