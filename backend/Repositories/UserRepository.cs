using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Repository;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace backend_asp_template.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<WithPagination<User>> GetAllUserAsync(int page, int perPage, string searchText)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(u => u.Name.ToLower().Contains(searchText.ToLower()));
            }

            return await CoreUtils.GetPaginatedListAsync(query, page, perPage, q => q.OrderByDescending(u => u.Id));
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id) ?? null!;
        }

        public async Task<User> AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUserAsync(int id)
        {
            var user = await GetUserByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return user;
            }
            return null!;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users.
                FirstOrDefaultAsync(u => u.Email == email) ?? null!;
        }

        public async Task<List<User>> MultiDeleteUserAsync(int[] ids)
        {
            List<User> users = [];


            foreach (int id in ids)
            {

                var user = await GetUserByIdAsync(id);


                if (user != null)
                {
                    users.Add(user);
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();

                }
            }


            return users;

        }


        public async Task<WithPagination<Login>> GetUserLoginActivity(int page, int perPage, int id)
        {
            IQueryable<Login> logins = _context.Logins.Where(x => x.UserId == id);

            return await CoreUtils.GetPaginatedListAsync(logins, page, perPage, q => q.OrderByDescending(u => u.Id));
        }



        public async Task<bool> UpdateUserPassword(int id, ChangePasswordDTO changePasswordDTO)
        {

            var user = await GetUserByIdAsync(id);
            if (user != null)
            {
                if (changePasswordDTO.OldPassword == user.Password)
                {
                    user.Password = changePasswordDTO.NewPassword;
                    _context.Users.Update(user);
                    return await _context.SaveChangesAsync() > 0;

                }
                else return false;
            }
            return false;


        }


    }

}
