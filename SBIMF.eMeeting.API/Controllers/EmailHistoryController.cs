using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.email;
using SBIMF.eMeeting.DTO.Transaction.Email;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmailHistoryController : ControllerBase
    {
        private readonly EmailHistoryComponent _component;

        public EmailHistoryController(EmailHistoryComponent component)
        {
            _component = component;
        }
        [HttpPost("InsertEmailHistory")]
        public async Task<IActionResult> InsertEmailHistory([FromBody]EmailHistoryRequest request)
        {
            return Ok(await _component.InsertEmailHistory(request));
        }
        [HttpGet("GetEmailHistory/{meetingId}")]
        public async Task<IActionResult> GetEmailHistory(Guid meetingId)
        {
            var response = await _component.GetEmailHistoryAsync(meetingId);
            return Ok(response);
        }
    }
}
