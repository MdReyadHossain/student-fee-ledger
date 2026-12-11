using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using backend_asp_template.Models.DTOs;

namespace backend_asp_template.Helpers.Validator
{
    public class UserDTOValidator : AbstractValidator<UserDTO>
    {
        public UserDTOValidator()
        {
            RuleFor(user => user.Name)
                .NotEmpty().WithMessage("Name should not be empty.")
                .MaximumLength(100)
                .WithMessage("Name can not be exceed 100 character.");

            RuleFor(user => user.Email)
                .NotEmpty().WithMessage("Email should not be empty.")
                .MaximumLength(100)
                .EmailAddress().WithMessage("Invalid email format. Please provide a valid email address.");

            RuleFor(user => user.Password)
                .NotEmpty().WithMessage("Password should not be empty.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .Matches(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$")
                .WithMessage("Password must contain letters and numbers.");
        }
    }
}