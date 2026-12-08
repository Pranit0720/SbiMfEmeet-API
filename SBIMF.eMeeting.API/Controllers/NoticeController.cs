using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.Meeting;
using SBIMF.eMeeting.Business.Components.Transaction.Notice;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.DTO.Transaction.Notice;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NoticeController : ControllerBase
    {
        private readonly NoticeComponent _noticeComponent;

        public NoticeController(NoticeComponent noticeComponent)
        {
            _noticeComponent = noticeComponent;
        }

        [HttpPost("InsertNoticeForMeeting")]
        public async Task<IActionResult> InsertNotice([FromBody] NoticeCreateRequestDTO request)
        {
            var (isSuccess, message) = await _noticeComponent.InsertNotice(request);

            if (isSuccess)
                return Ok(new { IsSuccess = true, Message = message });

            return Ok(new { IsSuccess = false, Message = message });
        }

        [HttpGet("GetNoticeById/{noticeId}")]
        public async Task<IActionResult> GetNoticeById(Guid noticeId)
        {
            var (isSuccess, message, notice) = await _noticeComponent.GetNoticeByIdAsync(noticeId);

            if (!isSuccess || notice == null)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = notice });
        }

        [HttpPost("UpdateNotice")]
        public async Task<IActionResult> UpdateNotice([FromBody] NoticeUpdateRequestDTO request)
        {
            var (isSuccess, message) = await _noticeComponent.UpdateNoticeAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }

        [HttpGet("GetNoticeByMeetingId/{meetingId}")]
        public async Task<IActionResult> GetNoticeByMeetingId(Guid meetingId)
        {
            var (isSuccess, message, notice) = await _noticeComponent.GetNoticeBymeetingIdAsync(meetingId);

            if (!isSuccess || notice == null)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = notice });
        }
    }
}
