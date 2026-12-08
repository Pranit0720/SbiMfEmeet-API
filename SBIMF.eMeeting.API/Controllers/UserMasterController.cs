using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.Business.Components.Master.UserMasterComponent;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class UserMasterController : ControllerBase
    {

        private readonly UserMasterComponent _userMasterComponent; // Your service interface

        public UserMasterController(UserMasterComponent userMasterComponent)
        {
            _userMasterComponent = userMasterComponent;
        }

        [HttpGet("GetUsersByEntityId")]
        public async Task<IActionResult> GetUsersByEntity([FromQuery] Guid entityId)
        {
            var (isSuccess, message, users) = await _userMasterComponent.UserDetailsByEntityId(entityId);

            if (!isSuccess)
            {
                return Ok(new { success = false, message });
            }

            return Ok(new { success = true, message, data = users });
        }
        
        [HttpGet("GetCheckersByEntityId")]
        public async Task<IActionResult> GetCheckersByEntity([FromQuery] Guid entityId)
        {
            var (isSuccess, message, users) = await _userMasterComponent.GetAllCheckerDetailsByEntityId(entityId);

            var response = new ApiResponse<List<UserDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = users?.ToList() ?? new List<UserDto>()
            };

            return Ok(response);
        }

        [HttpPost("InsertUserDetail")]
        public async Task<IActionResult> InsertUserDetail([FromBody] UserCreateDto user)
        {

            var (isSuccess, message) = await _userMasterComponent.InsertUserDetails(user);

            return Ok(new { IsSuccess = isSuccess, Message = message });

        }
        [HttpPost("UpdateUserDetail")]
        public async Task<IActionResult> UpdateUserDetail([FromBody] UserUpdateDto user)
        {

            var (isSuccess, message) = await _userMasterComponent.UpdateUserDetails(user);

            return Ok(new { IsSuccess = isSuccess, Message = message });

        }
        [AllowAnonymous]
        //[Authorize(Policy = "MakerOnly")
        [HttpPost("getUserByUserId")]
        public async Task<IActionResult> getUserByUsername([FromBody] Guid UserId)
        {
            var (isSuccess, message, users, entityIds) = await _userMasterComponent.GetUserDetaisByUsername(UserId);
            var data1 = new { userDetails = users, EntityIds = entityIds };
            var response = new ApiResponse<object> // Change UserGetById to object to allow anonymous type
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = data1
            };

            return Ok(response);
        }

        [HttpPost("DeleteUserByUserId")]
        public async Task<IActionResult> DeleteUserByUserId([FromBody] Guid userId)
            {
            var (isSuccess, message) = await _userMasterComponent.DeleteUser(userId);

            if (!isSuccess)
            {
                return Ok(new { success = false, message });
            }

            return Ok(new { success = true, message = message });

        }

        [HttpPost("DeleteMultipleUsersById")]
        public async Task<IActionResult> DeleteMultipleUsersById([FromBody] DeleteUsersRequest request)
        {
            if (string.IsNullOrEmpty(request.UserIds) || request.UserIds.Split(',').Length == 0)
            {
                return BadRequest(new { success = false, message = "No User IDs provided." });
            }

            if (request.DeletedBy == Guid.Empty)
            {
                return BadRequest(new { success = false, message = "Invalid Deletion User ID." });
            }

            var (isSuccess, message) = await _userMasterComponent.DeleteMultipleUsers(request.UserIds, request.DeletedBy);

            if (!isSuccess)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { success = false, message });
            }

            return Ok(new { success = true,message= message });
        }

        [AllowAnonymous]
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var (isSuccess, message, users) = await _userMasterComponent.GetAllUsers();

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, message });
            }

            return Ok(new { IsSuccess = true, message, data = users });
            
        }
        [HttpGet("GetAllActiveUsers")]
        public async Task<IActionResult> GetAllActiveUsers()
        {
            var (isSuccess, message, users) = await _userMasterComponent.GetAllActiveUsers();

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, message });
            }

            return Ok(new { IsSuccess = true, message, data = users });
        }

        [HttpGet("GetUsersForForum")]
        public async Task<IActionResult> GetUsersForForum(Guid entityId)
        {
            var (isSuccess, message, users) = await _userMasterComponent.GetUsersByEntityIdAsync(entityId);

            return Ok(new ApiResponse<List<UserForForumDto>>
            {
                IsSuccess = isSuccess,
                Message=message,
                Data=users
            });
        }

        [HttpGet("GetCheckersByEntityAndForum")]
        public async Task<IActionResult> GetCheckersByEntityAndForum([FromQuery] Guid entityId, [FromQuery] Guid forumId)
        {
            var result = await _userMasterComponent.GetAllCheckersByEntityAndForumAsync(entityId, forumId);

            return Ok(new ApiResponse<List<UserForForumDto>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            });
        }

        [HttpPost("GetAllUsersByForumId")]
        public async Task<IActionResult> GetUsersByForum([FromBody] GetForumRequestDTO dto)
        {
            var (isSuccess, message, users) = await _userMasterComponent.GetUsersByForumAccessAsync(dto);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = users });
        }

        [HttpGet("emailnotificationusers/{forumId}")]
        public async Task<IActionResult> GetUsersByEmailNotifications(Guid forumId)
        {
            return Ok(await _userMasterComponent.GetUsersByEmailNotificationsAsync(forumId));

            
        }

    }
}
