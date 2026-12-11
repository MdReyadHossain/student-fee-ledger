using System.Threading.Tasks;
using backend_asp_template.Models.DTOs;

namespace backend_asp_template.Interfaces.Repository
{
    public interface IAuthRepository<T>
    {
        Task<T> Authenticate(LoginDTO login);
        Task<T> SetVerificationCode(string verificationCode, ForgetPasswordDTO forgetPasswordDTO);
        Task<T> VerifyResetPasswordCode(VerifyEmailDTO verifyDTO);
        Task<T> ResetPassword(NewPasswordDTO passwordDTO);
    }
}
