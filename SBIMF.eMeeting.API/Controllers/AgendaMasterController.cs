using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.Business.Components.Transaction.Agenda;
using SBIMF.eMeeting.Business.Components.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;

namespace SBIMF.eMeeting.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendaMasterController : ControllerBase
    {
        private readonly AgendaMasterComponent _agendaMasterComponent;

        public AgendaMasterController(AgendaMasterComponent agendaMasterComponent)
        {
            _agendaMasterComponent = agendaMasterComponent;
        }

        //[HttpPost("InsertAgenda")]
        //public async Task<IActionResult> InsertMasterAgenda([FromBody] AgendaMasterCreateRequestDTO request)
        //{

        //    var (isSuccess, message, agendaId) = await _agendaMasterComponent.InsertAgendaMaster(request);

        //    if (!isSuccess)
        //    {
        //        return Ok(new { IsSuccess = false, Message = message });
        //    }

        //    return Ok(new { IsSuccess = true, Message = message, Data = agendaId });

        //}

        [HttpGet("GetApprovedAgendasByMeetingId")]
        public async Task<IActionResult> GetApprovedAgendasByMeetingId([FromQuery] Guid meetingId)
        {
            return Ok(await _agendaMasterComponent.GetApprovedAgendasByMeetingIdAsync(meetingId));
        
        }

    }
}
