using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.DTO.Master.ForumMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ForumController : ControllerBase
    {
        private readonly ForumComponent _forumComponent;

        public ForumController(ForumComponent forumComponent)
        {
            _forumComponent = forumComponent;
        }

        [HttpPost("CreateForum")]
        public async Task<IActionResult> CreateForum([FromBody] ForumFormDto dto)
        {
            var (isSuccess, message) = await _forumComponent.CreateForumFromForm(dto);

            return Ok(new
            {
                IsSuccess = isSuccess,
                Message = message
            });
        }


        [HttpPost("getaccess")]
        public async Task<IActionResult> GetForumAccess([FromBody] GetForumByUserAccessRequestDto dto)
        {
            var (isSuccess, message, data) = await _forumComponent.GetForumAccess(dto);

            if (isSuccess && data != null)
                return Ok(new { isSuccess,  message, data });

            return Ok(new { isSuccess, message });
        }


        [AllowAnonymous]
        [HttpGet("GetForumById/{forumId}")]
        public async Task<IActionResult> GetForumById(Guid forumId)
        {
            var (isSuccess, message, data) = await _forumComponent.GetForumByIdAsync(forumId);

            if (isSuccess && data != null)
            {
                return Ok(new { IsSuccess = true, Message = message, Data = data });
            }

            return Ok(new { IsSuccess = false, Message = message });
        }

        [HttpPost("updateforum")]
        public async Task<IActionResult> UpdateForum([FromBody] ForumUpdateFormDto formDto)
        {
            var (isSuccess, message) = await _forumComponent.UpdateForumFromFormAsync(formDto);

            if (isSuccess)
                return Ok(new { IsSuccess = true, Message = message });

            return Ok(new { IsSuccess = false, Message = message });
        }


        [HttpPost]
        public async Task<IActionResult> DeleteForum([FromBody] DeleteForumDTO dto)
        {
            var (isSuccess, message) = await _forumComponent.DeleteForumAsync(dto);

            if (isSuccess)
                return Ok(new { IsSuccess = true, Message = message });

            return Ok(new { IsSuccess = false, Message = message });
        }

        [HttpGet("GetForumDetailsByEntityId")]
        public async Task<IActionResult> GetForumDetailsByEntityId(Guid entityId)
        {
            var (isSuccess, message, forums) = await _forumComponent.GetForumDetailsByEntityIdAsync(entityId);

            if (!isSuccess)
            {

                return Ok(new { isSuccess, message });

            }

            return Ok(new { isSuccess, message, data = forums });
        }
        [HttpPost("deleteselected")]
        public async Task<IActionResult> DeleteSelected([FromBody] DeleteSeletedForumsRequestDTO request)
        {

            var result = await _forumComponent.DeleteSelectedForumsAsync(request);

           
                return Ok(new { success = result.Item1, message = result.Item2 });

           
        }

    }
}

