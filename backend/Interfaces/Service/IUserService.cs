using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Models;

namespace backend_asp_template.Interfaces.Service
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
