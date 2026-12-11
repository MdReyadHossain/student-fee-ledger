using AutoMapper;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Repository;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using backend_asp_template.Repositories;

namespace backend_asp_template.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<ServiceReturn<UserResponse>> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user != null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = true,
                    Message = "Successfully found the user!",
                    Data = _mapper.Map<UserResponse>(user)
                };
            }
            return new ServiceReturn<UserResponse>
            {
                Success = false,
                Message = "User not found!",
                Data = null!
            };
        }

        public async Task<ServiceReturn<WithPagination<UserResponse>>> GetAllUsersAsync(int page, int perPage, string searchText)
        {
            var data = await _userRepository.GetAllUserAsync(page, perPage, searchText);
            return new ServiceReturn<WithPagination<UserResponse>>
            {
                Success = true,
                Message = "Successfully found users!",
                Data = _mapper.Map<WithPagination<UserResponse>>(data)
            };
        }

        public async Task<ServiceReturn<UserResponse>> AddUserAsync(UserDTO userDto)
        {
            var existedUser = await _userRepository.GetUserByEmailAsync(userDto.Email);
            if (existedUser != null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "This Email is already registered!",
                    Data = _mapper.Map<UserResponse>(existedUser)
                };
            }
            var user = _mapper.Map<User>(userDto);
            var newUser = await _userRepository.AddUserAsync(user);
            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = "Successfully created an user!",
                Data = _mapper.Map<UserResponse>(newUser)
            };
        }

        public async Task<ServiceReturn<UserResponse>> UpdateUserAsync(UserDTO userDto)
        {
            var user = await _userRepository.GetUserByIdAsync(userDto.Id);
            var existedUser = await _userRepository.GetUserByEmailAsync(userDto.Email);

            if (user is null)
            {
                return new ServiceReturn<UserResponse>
                {
                    Success = false,
                    Message = "User not found!",
                    Data = null!
                };
            }
            if (existedUser != null)
            {
                if (user.Id != existedUser.Id)
                {
                    return new ServiceReturn<UserResponse>
                    {
                        Success = false,
                        Message = "This Email is already registered!",
                        Data = null!
                    };
                }
            }
            user.Name = userDto.Name;
            user.Email = userDto.Email;
            user.UpdatedAt = DateTime.UtcNow;
            var updatedUser = _mapper.Map<UserResponse>(await _userRepository.UpdateUserAsync(user));
            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = "Successfully updated user profile!",
                Data = updatedUser
            };
        }
        public async Task<ServiceReturn<UserResponse>> DeleteUserAsync(int id)
        {
            var deletedUser = _mapper.Map<UserResponse>(await _userRepository.DeleteUserAsync(id));
            return new ServiceReturn<UserResponse>
            {
                Success = true,
                Message = "Successfully deleted user!",
                Data = deletedUser
            };
        }

        public async Task<ServiceReturn<List<UserResponse>>> MultiDeleteUserAsync(int[] ids)
        {
            var deletedUsers = await _userRepository.MultiDeleteUserAsync(ids);

            if (deletedUsers.Count == 0)
            {
                return new ServiceReturn<List<UserResponse>>
                {
                    Success = false,
                    Message = "User not found!",
                    Data = null!
                };
            }
            return new ServiceReturn<List<UserResponse>>
            {
                Success = true,
                Message = "Successfully deleted selected users!",
                Data = _mapper.Map<List<UserResponse>>(deletedUsers)
            };
        }

        public async Task<ServiceReturn<WithPagination<LoginActivityResponse>>> GetUserLoginActivity(int id)
        {
            var logins = await _userRepository.GetUserLoginActivity(1, 10, id);
            WithPagination<LoginActivityResponse> loginActivityResponse = new WithPagination<LoginActivityResponse>
            {
                Count = logins.Count,
                Page = logins.Page,
                Pages = logins.Pages,
                PerPage = logins.PerPage,
                Rows = []
            };
            foreach (var login in logins.Rows)
            {
                LoginActivityResponse loginActivity = new LoginActivityResponse
                {
                    Id = login.Id,
                    GeoLocation = login.GeoLocation,
                    IpAddress = login.IpAddress,
                };
                loginActivityResponse.Rows.Add(loginActivity);
            }

            if (logins.Count == 0 || logins == null)
            {
                return new ServiceReturn<WithPagination<LoginActivityResponse>>
                {
                    Success = false,
                    Message = "Successfully deleted selected users!",
                    Data = null!
                };
            }
            return new ServiceReturn<WithPagination<LoginActivityResponse>>
            {
                Success = true,
                Message = "Successfully deleted selected users!",
                Data = loginActivityResponse
            };


        }




        public async Task<ServiceReturn<object>> ChangePasswordAsync(int id, ChangePasswordDTO changePasswordDTO)
        {
            bool isUpdatePassword = await _userRepository.UpdateUserPassword(id, changePasswordDTO);


            if (isUpdatePassword)
            {
                return new ServiceReturn<object>
                {
                    Success = true,
                    Message = " Password Updated Successfully !",
                    Data = new
                    {
                        id = id
                    }

                };
              
            }
            else
            return new ServiceReturn<object>
            {
                Success = false,
                Message = "Invalid password!",
                
            };
        }
    }
}
