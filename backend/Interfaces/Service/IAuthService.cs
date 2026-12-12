using backend.Helpers.Utils;
using backend.Models.DTOs;
using backend.Models;
using backend.Models.Entities;

namespace backend.Interfaces.Service
{
    public interface IAuthService<T>
    {
        Task<ServiceReturn<LoginResponse<T>>> GetAuthenticate(LoginDTO login);
        Task<ServiceReturn<T>> SetVerificationCode(ForgetPasswordDTO forgetPasswordDTO);
        Task<ServiceReturn<T>> VerifyResetPasswordCode(VerifyEmailDTO verifyDTO);
        Task<ServiceReturn<UserResponse>> ResetPassword(NewPasswordDTO passwordDTO);
    }
}
