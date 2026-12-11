using System;
using System.Linq;
using System.Threading.Tasks;
using backend_asp_template.Interfaces.Repository;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Repositories
{
    public class AuthRepository : IAuthRepository<User>
    {
        private readonly AppDbContext _context;
        private readonly IUserIpService _userIpService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthRepository(AppDbContext context, IUserIpService userIpService, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userIpService = userIpService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<User> Authenticate(LoginDTO login)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == login.Email);

            var userIp = _userIpService.GetUserIpAddress(httpContext!);
            var userIpInfo = await _userIpService.GetIpAsync(userIp);

            if (user is null || user.Password != login.Password)
            {
                return null!;
            }
            try
            {
                await _context.Logins.AddAsync(new Login
                {
                    IpAddress = userIpInfo?.Ip!,
                    GeoLocation = userIpInfo?.Geoloction!,
                    User = user,
                });
                await _context.SaveChangesAsync();
            }
            catch
            {
                return user;
            }

            return user;
        }

        public async Task<User> SetVerificationCode(string verificationCode, ForgetPasswordDTO forgetPasswordDTO)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == forgetPasswordDTO.Email);
            if (user is null)
            {
                return user!;
            }

            var verificationEmail = new VerificationEmail
            {
                User = user,
                Code = verificationCode,
            };

            await _context.VerificationEmails.AddAsync(verificationEmail);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> VerifyResetPasswordCode(VerifyEmailDTO verifyDTO)
        {
            var user = await _context.VerificationEmails
                                    .Include(v => v.User)
                                    .Where(u => u.User.Email == verifyDTO.Email)
                                    .OrderByDescending(u => u.Id)
                                    .FirstOrDefaultAsync();

            var verifiedUser = user?.Code == verifyDTO?.Code ? user : null;

            if (verifiedUser == null)
                return null!;

            if (verifiedUser.CreatedAt.AddMinutes(5) < DateTime.UtcNow)
                return null!;

            return verifiedUser.User;
        }

        public async Task<User> ResetPassword(NewPasswordDTO passwordDTO)
        {
            var verification = await _context.VerificationEmails
                                    .Include(v => v.User)
                                    .Where(v => v.User.Id == passwordDTO.Id)
                                    .OrderByDescending(v => v.Id)
                                    .FirstOrDefaultAsync();

            var user = await _context.Users
                                    .Where(u => u.Id == passwordDTO.Id)
                                    .OrderByDescending(v => v.Id)
                                    .FirstOrDefaultAsync();

            if (user is null) return null!;

            user.Password = passwordDTO?.NewPassword!;
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            _context.VerificationEmails.Remove(verification!);
            await _context.SaveChangesAsync();

            return user;
        }
    }
}
