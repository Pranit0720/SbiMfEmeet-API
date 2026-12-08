using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.Meeting;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingController : ControllerBase
    {
        private readonly MeetingComponent _meetingComponent;

        public MeetingController(MeetingComponent meetingComponent)
        {
            _meetingComponent = meetingComponent;
        }

        [HttpGet("GetAllMeetings")]
        public async Task<IActionResult> GetAllMeetings()
        {
            var (isSuccess, message, data) = await _meetingComponent.GetAllMeetingsAsync();

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        /// <summary>
        /// Insert a new meeting
        /// </summary>
        [HttpPost("InsertMeeting")]
        public async Task<IActionResult> InsertMeeting([FromBody] MeetingCreateRequestDTO request)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var (isSuccess, message, meetingId) = await _meetingComponent.InsertMeeting(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }
            
            
            return Ok(new { IsSuccess = true, Message = message, Data = meetingId });

        }

        [AllowAnonymous]
        [HttpGet("GetMeetingById/{meetingId}")]
        public async Task<IActionResult> GetMeetingById(Guid meetingId)
        {
            var (isSuccess, message, meeting) = await _meetingComponent.GetMeetingByIdAsync(meetingId);

            if (!isSuccess || meeting == null)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = meeting });
        }

        [HttpPost("UpdateMeeting")]
        public async Task<IActionResult> UpdateMeeting([FromBody] MeetingUpdateRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var (isSuccess, message) = await _meetingComponent.UpdateMeetingAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }

        [HttpPost("deleteMeeting")]
        public async Task<IActionResult> DeleteMeeting([FromBody] Guid meetingId)
        {
            var result = await _meetingComponent.DeleteMeetingAsync(meetingId);

            if (!result.Item1) // if isSuccess = false
                return BadRequest(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }

        [HttpGet("GetMeetingsForUploadMinutes")]
        public async Task<IActionResult> GetMeetingsForUploadMinutes(Guid forumId)
        {
            return Ok(await _meetingComponent.GetMeetingsForDraftMinutesAsync(forumId));


        }

        [HttpPost("GetMeetingsByUserAccess")]
        public async Task<IActionResult> GetMeetingsByUserAccess([FromBody] GetMeetingByUserAccessRequestDto request)
        {
            var (isSuccess, message, data) = await _meetingComponent.GetMeetingsByUserAccessAsync(request);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        [HttpGet("GetMeetingDetailsByForumId")]
        public async Task<IActionResult> GetMeetingDetailsByForumId([FromQuery]Guid forumId)
        {
            return Ok(await _meetingComponent.GetMeetingDetailsByForumIdAsync(forumId));

        }




    }
}
