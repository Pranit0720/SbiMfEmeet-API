using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.ATR;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ATRController : ControllerBase
    {
        readonly private ATRComponent _atrComponent;

        public ATRController(ATRComponent atrComponent)
        {
            _atrComponent = atrComponent;
        }

        [Authorize]
        [HttpGet("GetAllATRByMeetingId")]
        public async Task<IActionResult> GetAllATRByMeetingId(Guid meetingId)
        {
            return Ok(await _atrComponent.GetAllATRByMeetingIdAsync(meetingId));
        }

        [Authorize]
        [HttpPost("GetAtrReport")]
        public async Task<IActionResult> GetAtrReport([FromBody] AtrReportRequestDto request)
        {
            return Ok(await _atrComponent.GetAtrReportAsync(request));
        }

        [AllowAnonymous]
        [HttpGet("GetATRById")]
        public async Task<IActionResult> GetATRById(Guid atrId)
        {
            return Ok(await _atrComponent.GetATRByIdAsync(atrId));
        }

        [Authorize]
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertATRDetails([FromBody] ATRInsertRequestDto request)
        {
            return Ok(await _atrComponent.InsertATRDetailsAsync(request));
        }

        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateATR([FromBody] ATRUpdateRequestDto request)
        {
            return Ok(await _atrComponent.UpdateATRAsync(request));
        }

        [Authorize]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteATR([FromBody] ATRDeleteRequestDto request)
        {
            return Ok(await _atrComponent.DeleteATRAsync(request));
        }

        [Authorize]
        [HttpPost("getATRbyuserforum")]
        public async Task<IActionResult> GetATRByUserAndForum([FromBody] GetATRRequest request)
        {
            var result = await _atrComponent.GetATRByUserAndForumIdAsync(request);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("updatedetails")]
        public async Task<IActionResult> UpdateATRDetails([FromBody] UpdateATRRequest request)
        {
            var response = await _atrComponent.UpdateATRDetailsAsync(request);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("GetATRUserEmailsByEntity/{entityId}")]
        public async Task<IActionResult> GetATRUserEmailsByEntity(Guid entityId)
        {
            var response = await _atrComponent.GetATRUserEmailsByEntityAsync(entityId);
            return Ok(response);
        }
    }
}
