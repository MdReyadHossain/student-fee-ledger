using System;

namespace backend_asp_template.Models.DTOs
{
    public class CreateBranchRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
    }

    public class BranchDto
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
