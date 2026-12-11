using AutoMapper;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Repository;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace backend_asp_template.Services
{
    public class AuthService : IAuthService<UserResponse>
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IAuthRepository<User> _authRepository;
        private readonly IEmailSender _emailSender;
        private readonly string _frontendBsaeUrl;

        public AuthService(IConfiguration configuration, IWebHostEnvironment env, IAuthRepository<User> authRepository, IEmailSender emailSender, IMapper mapper)
        {
            _configuration = configuration;
            _authRepository = authRepository;
            _emailSender = emailSender;
            _mapper = mapper;
            if (env.IsProduction())
                _frontendBsaeUrl = configuration[CoreConstant.ENV_FRONT_END_BASE_URL]!;
            else
            {
                DotNetEnv.Env.Load();
                _frontendBsaeUrl = Environment.GetEnvironmentVariable(CoreConstant.ENV_FRONT_END_BASE_URL)!;
            }
        }

        public async Task<ServiceReturn<LoginResponse<UserResponse>>> GetAuthenticate(LoginDTO login)
        {
            var user = await _authRepository.Authenticate(login);

            if (user == null)
            {
                return new ServiceReturn<LoginResponse<UserResponse>>
                {
                    Success = false,
                    Data = null!,
                };
            }

            var issuer = _configuration[CoreConstant.CONFIG_JWT_ISSUER];
            var audience = _configuration[CoreConstant.CONFIG_JWT_AUDIENCE];
            var key = _configuration[CoreConstant.CONFIG_JWT_KEY];
            var tokenValidity = _configuration.GetValue<int>(CoreConstant.CONFIG_JWT_VALIDITY);
            var tokenExpireTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidity);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, user.Name),
                    new Claim(JwtRegisteredClaimNames.Email, login.Email),
                }),
                Expires = tokenExpireTimeStamp,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? "")), SecurityAlgorithms.HmacSha512Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            var loginRes = new LoginResponse<UserResponse>
            {
                Token = accessToken,
                User = _mapper.Map<UserResponse>(user)
            };

            return new ServiceReturn<LoginResponse<UserResponse>>
            {
                Success = true,
                Data = loginRes
            };
        }

        public async Task<ServiceReturn<UserResponse>> SetVerificationCode(ForgetPasswordDTO forgetPasswordDTO)
        {
            string code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();
            var user = await _authRepository.SetVerificationCode(code, forgetPasswordDTO);

            if (user == null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "User not found by this email.",
                    Data = _mapper.Map<UserResponse>(user!)
                };
            }
            var verificationObj = new
            {
                userId = user.Id,
                email = user.Email,
                code
            };
            string verificationEncodedCode = TextFormatter<object>.ConvertBase64(verificationObj);
            string verificationUrl = $"{_frontendBsaeUrl}/user/reset-password/{verificationEncodedCode}";

            string userEmail = forgetPasswordDTO.Email;
            string subject = "Password Reset Request!";
            string body = HtmlCollections.GeResetPasswordEmail(user.Name, verificationUrl);

            await _emailSender.SendEmailAsync(userEmail, subject, body);
            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = $"Reset password link has been sent to {userEmail}",
                Data = null!
            };
        }

        public async Task<ServiceReturn<UserResponse>> VerifyResetPasswordCode(VerifyEmailDTO verifyDTO)
        {
            var user = await _authRepository.VerifyResetPasswordCode(verifyDTO);

            if (user == null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "Invalid verification code or code has expired!",
                    Data = null!
                };
            }

            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = "Verification successful!",
                Data = _mapper.Map<UserResponse>(user)
            };
        }

        public async Task<ServiceReturn<UserResponse>> ResetPassword(NewPasswordDTO passwordDTO)
        {
            if (passwordDTO.NewPassword != passwordDTO.ConfirmPassword)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "New password and confirm password do not match!",
                    Data = null!
                };
            }
            var user = await _authRepository.ResetPassword(passwordDTO);

            if (user == null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "User has been removed!",
                    Data = null!
                };
            }

            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = "Successfully password has reset!",
                Data = _mapper.Map<UserResponse>(user)
            };
        }
    }
}
