using System;
using System.Collections.Generic;

namespace backend_asp_template.Models.DTOs
{
    public class CreateCourseItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public int? Fee { get; set; }
    }

    public class CreateProgramRequest
    {
        public string Name { get; set; } = string.Empty;
        public List<CreateCourseItemRequest> Courses { get; set; } = new();
    }

    public class UpdateCourseFeeRequest
    {
        public int? Fee { get; set; }
    }

    public class CourseDto
    {
        public long Id { get; set; }
        public long ProgramId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Fee { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ProgramDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<CourseDto> Courses { get; set; } = new();
    }
}
