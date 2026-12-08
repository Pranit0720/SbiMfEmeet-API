using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.AgendaACK;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AgendaACK;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendaACKController : ControllerBase
    {
        private readonly AgendaACKComponent _agendaACKComponent;
        public AgendaACKController(AgendaACKComponent agendaACKComponent)
        {
            _agendaACKComponent = agendaACKComponent;
        }
        [HttpGet("GetAcknowledgements")]
        public async Task<IActionResult> GetAcknowledgements([FromQuery]Guid meetingId)
        {
            if (meetingId == Guid.Empty)
                return BadRequest(new { IsSuccess = false, Message = "Invalid meeting ID.", Data = (List<object>?)null });

            var (isSuccess, message, acknowledgements) = await _agendaACKComponent.GetAllAcknowledgement(meetingId);

            // API
            return Ok(new ApiResponse<List<AgendaACKDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = acknowledgements  
            });

        }

    }
}
