using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend_asp_template.Controllers
{
    // Controllers/UserController.cs
    [ApiController]
    [Route("api/user")]
    [ValidateModel]
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IPaymentGatewayService _paymentGatewayService;

        public UserController(IUserService userService, IPaymentGatewayService paymentGatewayService)
        {
            _userService = userService;
            _paymentGatewayService = paymentGatewayService;
        }

        [AllowAnonymous]
        [HttpPost("payment")]
        public IActionResult PaymentCheckout()
        {
            try
            {
                var payment = _paymentGatewayService.Checkout();
                if (payment.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_CREATED, ApiResponse<object>.SuccessResponse(CoreConstant.RESPONSE_OK, payment.Message, payment.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_ERROR, payment.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> AddUser(UserDTO userDto)
        {
            try
            {
                var addService = await _userService.AddUserAsync(userDto);
                if (addService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_CREATED, ApiResponse<UserResponse>.SuccessResponse(CoreConstant.RESPONSE_CREATED, addService.Message, addService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_ERROR, addService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                if (userId == null)
                {
                    return StatusCode(CoreConstant.RESPONSE_UNAUTHORIZE, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_UNAUTHORIZE, "Unauthorized access."));
                }

                var getUserService = await _userService.GetUserByIdAsync(int.Parse(userId));
                if (getUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>.SuccessResponse(CoreConstant.RESPONSE_OK, getUserService.Message, getUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_ERROR, getUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var getUserService = await _userService.GetUserByIdAsync(id);
                if (getUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>.SuccessResponse(CoreConstant.RESPONSE_OK, getUserService.Message, getUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_ERROR, getUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAllUsers(int page = 1, int perPage = CoreConstant.PER_PAGE_ITEMS, string searchText = "")
        {
            try
            {
                var getAllUserService = await _userService.GetAllUsersAsync(page, perPage, searchText);
                if (getAllUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<WithPagination<UserResponse>>.SuccessResponse(CoreConstant.RESPONSE_OK, getAllUserService.Message, getAllUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<WithPagination<UserResponse>>.FailureResponse(CoreConstant.RESPONSE_ERROR, getAllUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<WithPagination<UserResponse>>.FailureResponse());
            }
        }


        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser(UserDTO userDto)
        {
            try
            {
                var updateUserService = await _userService.UpdateUserAsync(userDto);
                if (updateUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>.SuccessResponse(CoreConstant.RESPONSE_OK, updateUserService.Message, updateUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<object>.FailureResponse(CoreConstant.RESPONSE_ERROR, updateUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var deleteUserService = await _userService.DeleteUserAsync(id);
                if (deleteUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<UserResponse>.SuccessResponse(CoreConstant.RESPONSE_OK, deleteUserService.Message, deleteUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_NOT_FOUND, ApiResponse<UserResponse>.FailureResponse(CoreConstant.RESPONSE_NOT_FOUND, deleteUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> MultiDeleteUser(int[] ids)
        {
            try
            {
                var deleteUserService = await _userService.MultiDeleteUserAsync(ids);
                if (deleteUserService.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<object>.SuccessResponse(CoreConstant.RESPONSE_OK, deleteUserService.Message, deleteUserService.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<object>.FailureResponse(CoreConstant.RESPONSE_ERROR, deleteUserService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpGet("login-activity")]
        public async Task<IActionResult> GetUserLoginActivity()
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                if (userId == null)
                {
                    return StatusCode(CoreConstant.RESPONSE_UNAUTHORIZE, ApiResponse<WithPagination<LoginActivityResponse>>
                        .FailureResponse(CoreConstant.RESPONSE_UNAUTHORIZE, "Unauthorized access."));
                }

                var getLoginActivity = await _userService.GetUserLoginActivity(int.Parse(userId));
                if (getLoginActivity.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<WithPagination<LoginActivityResponse>>
                        .SuccessResponse(CoreConstant.RESPONSE_OK, getLoginActivity.Message, getLoginActivity.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_ERROR, ApiResponse<WithPagination<LoginActivityResponse>>
                        .FailureResponse(CoreConstant.RESPONSE_ERROR, getLoginActivity.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<UserResponse>.FailureResponse());
            }
        }

        [HttpPut("reset-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO changePasswordDTO)
        {

            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                var changePassword = await _userService.ChangePasswordAsync(Convert.ToInt32(userId), changePasswordDTO);

                if (changePassword.Success)
                {
                    return StatusCode(CoreConstant.RESPONSE_OK, ApiResponse<object>
                        .SuccessResponse(CoreConstant.RESPONSE_OK, changePassword.Message, changePassword.Data));
                }
                return StatusCode(CoreConstant.RESPONSE_NOT_FOUND, ApiResponse<object>
                    .FailureResponse(CoreConstant.RESPONSE_NOT_FOUND, changePassword.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<object>.FailureResponse());
            }
        }


    }
}
