using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.DraftMinute;
using SBIMF.eMeeting.Business.Components.Transaction.UploadMinute;
using SBIMF.eMeeting.DTO;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DraftMinuteController : ControllerBase
    {
        private readonly DraftMinuteComponent _component;

        public DraftMinuteController(DraftMinuteComponent component)
        {
            _component = component;
        }

        [HttpGet("GetDraftMinutesByUserAccess")]
        public async Task<IActionResult> GetDraftMinutesByUserAccess([FromQuery] Guid userId, [FromQuery] Guid entityId)
        {
            return Ok(await _component.GetUploadMinutesByUserAccessAsync(userId, entityId));

        }
        [HttpGet("{draftMinutesId}")]
        public async Task<IActionResult> GetDraftMinutesById(Guid draftMinutesId)
        {

            return Ok(await _component.GetDraftMinutesById(draftMinutesId));

        }
        [HttpPost("insert")]
        public async Task<IActionResult> InsertDraftMinute([FromBody] InsertDraftMinuteRequest dto)
        {
            return Ok(await _component.InsertDraftMinuteAsync(dto));
        }
        [HttpPost("update")]
        public async Task<IActionResult> UpdateDraftMinute([FromBody] UpdateDraftMinuteRequest dto)
        {
            return Ok(await _component.UpdateDraftMinuteAsync(dto));
        }

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteDraftMinute([FromBody] DraftMinuteDeleteDto dto)
        {
            return Ok(await _component.DeleteDraftMinuteAsync(dto));
        }
    }
}
