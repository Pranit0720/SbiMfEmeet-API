using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.IpadApi.Notes;
using SBIMF.eMeeting.Business.Components.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefferedAgendaController : ControllerBase
    {
        private readonly RefferedAgendaComponent _refferedAgendaComponent;
        public RefferedAgendaController(RefferedAgendaComponent refferedAgendaComponent)
        {
            _refferedAgendaComponent = refferedAgendaComponent;
        }
        [HttpGet("GetRefferedAgendaByUserId")]
        public async Task<IActionResult> GetRefferedAgendaByUserId(Guid userId)
        {
            var result = await _refferedAgendaComponent.GetRefferedAgendaByUserId(userId);

            var results = new ApiResponse<List<RefferedAgendaDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };
            return Ok(results);
        }
    }
}
