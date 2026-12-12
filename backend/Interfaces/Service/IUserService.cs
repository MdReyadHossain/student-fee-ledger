using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Helpers.Utils;
using backend.Models;

namespace backend.Interfaces.Service
{
    public interface IUserService
    {
        Task<ServiceReturn<UserResponse>> GetUserByIdAsync(int id);
        Task<ServiceReturn<WithPagination<UserResponse>>> GetAllUsersAsync(int page, int perPage, string searchText);
        Task<ServiceReturn<UserResponse>> AddUserAsync(UserDTO userDto);
        Task<ServiceReturn<UserResponse>> UpdateUserAsync(UserDTO userDto);
        Task<ServiceReturn<UserResponse>> DeleteUserAsync(int id);
        Task<ServiceReturn<List<UserResponse>>> MultiDeleteUserAsync(int[] ids);
        Task<ServiceReturn<WithPagination<LoginActivityResponse>>> GetUserLoginActivity(int id);
        Task<ServiceReturn<object>> ChangePasswordAsync(int id, ChangePasswordDTO changePasswordDTO);


    }
}
