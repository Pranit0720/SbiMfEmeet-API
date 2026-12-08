using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.AgendaAccess;
using SBIMF.eMeeting.Business.Components.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendaAccessController : ControllerBase
    {
        private readonly AgendaAccessComponent _component;

        public AgendaAccessController(AgendaAccessComponent agendaAccessComponent)
        {
            _component = agendaAccessComponent;
        }
        [HttpGet("GetAgendaAccesByUserIdAndMeetingId")]
        public async Task<IActionResult> GetAgendaAccesByUserIdAndMeetingId(Guid userId, Guid meetingId)
        {
            return Ok(await _component.GetAgendaAccesByUserIdAndMeetingIdAsync(userId,meetingId));
        }
        [HttpPost("insertagendaaccess")]
        public async Task<IActionResult> InsertAgendaAccess([FromBody] InsertAgendaAccessRequest request)
        {
            return Ok(await _component.InsertAgendaAccessAsync(request));
        }
        [HttpPost("updateuseragenda")]
        public async Task<IActionResult> UpdateUserAgenda([FromBody] UpdateUserAgendaRequest request)
        {
            return Ok( await _component.UpdateUserAgendaAsync(request));

           
        }

    }
}
