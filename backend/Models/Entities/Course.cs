using System;
using System.Collections.Generic;

namespace backend_asp_template.Models.Entities
{
    public class Course
    {
        public long Id { get; set; }
        public long ProgramId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Fee { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual Program Program { get; set; } = null!;
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
