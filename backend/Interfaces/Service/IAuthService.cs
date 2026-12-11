using backend_asp_template.Helpers.Utils;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models;
using backend_asp_template.Models.Entities;

namespace backend_asp_template.Interfaces.Service
{
    public interface IAuthService<T>
    {
        Task<ServiceReturn<LoginResponse<T>>> GetAuthenticate(LoginDTO login);
        Task<ServiceReturn<T>> SetVerificationCode(ForgetPasswordDTO forgetPasswordDTO);
        Task<ServiceReturn<T>> VerifyResetPasswordCode(VerifyEmailDTO verifyDTO);
        Task<ServiceReturn<UserResponse>> ResetPassword(NewPasswordDTO passwordDTO);
    }
}
