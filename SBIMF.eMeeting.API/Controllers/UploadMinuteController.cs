using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.Business.Components.Transaction.Meeting;
using SBIMF.eMeeting.Business.Components.Transaction.UploadMinute;
using SBIMF.eMeeting.DTO;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UploadMinuteController : ControllerBase
    {
        private readonly UploadMinuteComponent _component;

        public UploadMinuteController(UploadMinuteComponent component)
        {
            _component = component;
        }

        [HttpGet("GetAllUploadMinutes")]
        public async Task<IActionResult> GetAllUploadMinutes()
        {
            return Ok(await _component.GetAllUploadMinutesAsync());
        }
        [HttpGet("{uploadMinutesId}")]
        public async Task<IActionResult> GetUploadMinutesById(Guid uploadMinutesId)
        {
            
           return Ok(await _component.GetUploadMinutesById(uploadMinutesId));
                
        }
        [HttpGet("GetUploadMinutesByMeetingId/{meetingId}")]
        public async Task<IActionResult> GetUploadMinutesByMeetingId(Guid meetingId)
        {

            return Ok(await _component.GetUploadMinutesByMeetingId(meetingId));

        }
        [HttpPost("insert")]
        public async Task<IActionResult> InsertUploadMinute([FromBody] UploadMinuteInsertDto dto)
        {
            dto.EncryptionKey = "BBBBbbbbBBBBbbbbBBBBbbbbBBBBbbbb";
             return Ok(await _component.InsertUploadMinuteAsync(dto));

            
        }
        [HttpPost("update")]
        public async Task<IActionResult> UpdateUploadMinute([FromBody] UploadMinuteUpdateDto dto)
        {
            dto.EncryptionKey = "BBBBbbbbBBBBbbbbBBBBbbbbBBBBbbbb";
            return Ok(await _component.UpdateUploadMinuteAsync(dto));
        }
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteUploadMinute([FromBody] UploadMinuteDeleteDto dto)
        {
            return Ok(await _component.DeleteUploadMinuteAsync(dto));
        }

        [HttpGet("GetMeetingsForUploadMinutes")]
        public async Task<IActionResult> GetMeetingsForUploadMinutes(Guid forumId)
        {
            return Ok(await _component.GetMeetingsForUploadMinutesAsync(forumId));

           
        }

        [HttpGet("GetUploadMinutesByUserAccess")]
        public async Task<IActionResult> GetUploadMinutesByUserAccess([FromQuery] Guid userId, [FromQuery] Guid entityId)
        {
            return Ok(await _component.GetUploadMinutesByUserAccessAsync(userId, entityId));

            
        }

    }
}
