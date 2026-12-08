using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.IpadApi.Notes;
using SBIMF.eMeeting.Business.Components.IpadApi.Noting;
using SBIMF.eMeeting.Business.Components.IpadApi.SharedComponent;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.Noting;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotingController : ControllerBase
    {
        private readonly NotingComponent _notingComponent;
        public NotingController(NotingComponent notingComponent)
        {
            _notingComponent = notingComponent;
        }
        [HttpPost("DeleteNoting")]
        public async Task<IActionResult> DeleteNoting([FromBody]NotingDeleteDTO dto)
        {
            var (isSuccess, message) = await _notingComponent.DeleteNoting(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }
        [HttpGet("GetNotingByUserIdAndMeetingId")]
        public async Task<IActionResult> GetSharedNotingByUserId([FromQuery]Guid userId,[FromQuery] Guid meetingId)
        {
            var result = await _notingComponent.GetNotingByUserIdAndMeetinId(userId, meetingId);
            return Ok(result);
        }



    }
}
