using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend_asp_template.Controllers
{
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private IAuthService<UserResponse> _authService;

        public AuthController(IAuthService<UserResponse> authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            try
            {
                var loginRes = await _authService.GetAuthenticate(login);
                if (loginRes.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<LoginResponse<UserResponse>>.
                        SuccessResponse(CoreConstant.RESPONSE_OK, "Successfully login!", loginRes.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_FORBIDDEN, ApiResponse<WithPagination<UserResponse>>.
                    FailureResponse(CoreConstant.RESPONSE_FORBIDDEN, "Email or Password Incorrect"));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR,
                    ApiResponse<WithPagination<UserResponse>>.FailureResponse());
            }
        }

        [HttpPost("forget/password")]
        public async Task<IActionResult> ForgetPasswordEmail([FromBody] ForgetPasswordDTO passwordDTO)
        {
            try
            {
                var loginRes = await _authService.SetVerificationCode(passwordDTO);
                if (loginRes.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>
                        .SuccessResponse(CoreConstant.RESPONSE_OK, loginRes.Message, loginRes.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>
                    .FailureResponse(CoreConstant.RESPONSE_ERROR, loginRes.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR,
                    ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpGet("verify/reset/password")]
        public async Task<IActionResult> VerifyResetPassword(VerifyEmailDTO verifyDTO)
        {
            try
            {
                var result = await _authService.VerifyResetPasswordCode(verifyDTO);
                if (result.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>
                        .SuccessResponse(CoreConstant.RESPONSE_OK, result.Message, result.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>
                    .FailureResponse(CoreConstant.RESPONSE_ERROR, result.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR,
                    ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpPut("reset/password")]
        public async Task<IActionResult> ResetPassword([FromBody] NewPasswordDTO passwordDTO)
        {
            try
            {
                var result = await _authService.ResetPassword(passwordDTO);
                if (result.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>
                        .SuccessResponse(CoreConstant.RESPONSE_OK, result.Message, result.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>
                    .FailureResponse(CoreConstant.RESPONSE_ERROR, result.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR,
                    ApiResponse<UserResponse>.FailureResponse());
            }
        }
    }
}
