using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend_asp_template.Models.DTOs
{
    public class ForgetPasswordDTO
    {
        public string Email { get; set; } = string.Empty;
    }

    public class VerifyEmailDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class NewPasswordDTO
    {
        public int Id { get; set; }
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}