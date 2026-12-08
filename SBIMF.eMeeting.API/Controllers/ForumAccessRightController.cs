using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumAccessRight;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ForumAccessRightController : ControllerBase
    {
        private readonly ForumAccessRightComponent _component;

        public ForumAccessRightController(ForumAccessRightComponent component)
        {
            _component = component;
        }

        [HttpGet("GetUserForumByEntity")]
        public async Task<IActionResult> GetUserForumByEntity(Guid entityId)
        {
            var result= await _component.GetUserForumByEntityAsync(entityId);

            return Ok(new ApiResponse<List<UserForumDto>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data= result.Item3

            });
        }
        [HttpPost("InsertForumAccessRight")]
        public async Task<IActionResult> InsertForumAccessRight(InsertUserForumDto dto)
        {
            var result = await _component.InsertForumAccessRight(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message

            });
        }

        [HttpGet("GetForumAccessByUser")]
        public async Task<IActionResult> GetForumAccessByUser([FromQuery] Guid userId, [FromQuery] Guid entityId)
        {
            var result = await _component.GetForumAccessByUserAsync(userId, entityId);

            
            return Ok(new ApiResponse<List<ForumAccessDto>>
            {
                IsSuccess=result.IsSuccess,
                Message=result.Message,
                Data=result.Data
            });
        }

        [HttpPost("UpdateForumAccess")]
        public async Task<IActionResult> UpdateForumAccess([FromBody] UpdateForumAccessRequestDto request)
        {
            var result = await _component.UpdateForumAccessAsync(request);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message

            });
        }


        [HttpPost("DeleteUserForumById")]
        public async Task<IActionResult> DeleteUserForumById([FromBody] DeleteUserForumRequest request)
        {
           
                // Call service to delete the user forum
            var result = await _component.DeleteUserForumByIdAsync(request);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message

            });


        }
    }
}
