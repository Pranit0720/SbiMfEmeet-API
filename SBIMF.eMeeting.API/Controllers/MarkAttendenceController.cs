using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction;
using SBIMF.eMeeting.Business.Components.Transaction.MarkAttendence;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MarkAttendenceController : ControllerBase
    {
        private readonly MarkAttendenceComponent _markAttendenceComponent;
        public MarkAttendenceController(MarkAttendenceComponent markAttendenceComponent)
        {
            _markAttendenceComponent = markAttendenceComponent;
        }

        [HttpGet("GetUsersByMeetingIdAsync")]
        public async Task<IActionResult> GetUsersByMeetingIdAsync([FromQuery] Guid meetingId)
        {
            var (isSuccess, message, users) = await _markAttendenceComponent.GetUsersByMeetingIdAsync(meetingId);
            var result = new ApiResponse<List<MarkAttendenceDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = users

            };
            return Ok(result);
        }

        [HttpPost("InsertOrUpdateAttendanceAsync")]
        public async Task<IActionResult> InsertOrUpdateAttendanceAsync(InsertOrUpdateAttendanceDto insertOrUpdateAttendanceDto)
        {
            var (isSuccess, message) = await _markAttendenceComponent.InsertOrUpdateAttendanceAsync(insertOrUpdateAttendanceDto);
            var result = new ApiResponse<List<MarkAttendenceDTO>>
            {
                IsSuccess = isSuccess,
                Message = message

            };
            return Ok(result);
        }

        [HttpGet("GetAttendanceDataByMeetingIdAsync/{meetingId}")]
        public async Task<IActionResult> GetAttendanceDataByMeetingIdAsync(Guid meetingId)
        {
            var (isSuccess, message, users) = await _markAttendenceComponent.GetAttendanceDataByMeetingIdAsync(meetingId);
            var result = new ApiResponse<List<AttendanceDataDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = users

            };
            return Ok(result);
        }
    }
}
