using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.UserMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccessRightController : ControllerBase
    {
        private readonly AccessRightComponent _accessRightComponent;

        public AccessRightController(AccessRightComponent accessRightComponent)
        {
            _accessRightComponent = accessRightComponent;
        }

        [HttpGet("UserByAccessRightByEntity")]
        public async Task<IActionResult> GetUsersByEntity(Guid entityId)
        {
            var result = await _accessRightComponent.GetUsersByEntityIdAsync(entityId);

            return Ok(new ApiResponse<List<AccessRightUserDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Users
            });
            
        }

        [HttpGet("GetUsersWithAccess")]
        public async Task<IActionResult> GetUsersWithAccess(Guid entityId)
        {
            var result = await _accessRightComponent.GetUsersWithAccessAsync(entityId);

            return Ok(new ApiResponse<List<UserAccessDto>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Users
            });
        }
        [HttpGet("GetAllUsersWithAccess")]
        public async Task<IActionResult> GetAllUsersWithAccess()
        {
            var result = await _accessRightComponent.GetAllUsersWithAccessAsync();

            return Ok(new ApiResponse<List<UserAccessDto>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Users
            });
        }

        [HttpGet("GetAccessByUserAndEntityAsync")]
        public async Task<IActionResult> GetAccessRights([FromQuery] Guid userId, [FromQuery] Guid entityId)
        {
            var result = await _accessRightComponent.GetAccessByUserAndEntityAsync(userId, entityId);

            return Ok(new ApiResponse<AccessRightDTO>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Access
            });
        }

        [HttpPost("insert")]
        public async Task<IActionResult> InsertAccessRight([FromBody] AccessRightInsertDto dto)
        {
            var result = await _accessRightComponent.InsertAccessRightAsync(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2
                
            });
        }

        [HttpGet("GetAccessRightDetailsById/{AccessRightId}")]
        public async Task<IActionResult> GetAccessRightDetails(Guid AccessRightId)
        {
            var result = await _accessRightComponent.GetAccessRightDetailsByIdAsync(AccessRightId);

            return Ok(new ApiResponse<AccessRightDetailsDto>
            {
                IsSuccess = result.Success,
                Message = result.Message
                ,Data=result.Data

            });
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAccessRight([FromBody] AccessRightUpdateDto dto)
        {
            var result = await _accessRightComponent.UpdateAccessRightAsync(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2

            });
        }
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteAccessRight([FromBody] AccessRightDeleteDto dto)
        {
            var result = await _accessRightComponent.DeleteAccessRightAsync(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2

            });
        }
        [HttpPost("DeleteSelectedAccessRights")]
        public async Task<IActionResult> DeleteSelectedAccessRights([FromBody] DeleteAccessRightsRequest request)
        {
            var result = await _accessRightComponent.DeleteSelectedAccessRightsAsync(request);
            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2

            });
        }

        [HttpGet("getusersforaccessright/{entityId}")]
        public async Task<IActionResult> GetUsersForAccessRight(Guid entityId)
        {
            var (isSuccess, message, data) = await _accessRightComponent.GetUsersForAccessRightAsync(entityId);

            return Ok(new ApiResponse<List<UserForInsertAccessDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data= data

            });
        }

    }
}
