using backend.Helpers.Utils;
using backend.Models.DTOs;
using backend.Models.Entities;

namespace backend.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByIdAsync(int id);
        Task<WithPagination<User>> GetAllUserAsync(int page, int perPage, string searchText);
        Task<User> AddUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task<User> DeleteUserAsync(int id);
        Task<List<User>> MultiDeleteUserAsync(int[] id);
        Task<WithPagination<Login>> GetUserLoginActivity(int page, int perPage, int id);
        Task<bool> UpdateUserPassword(int id, ChangePasswordDTO changePasswordDTO);

    }
}
