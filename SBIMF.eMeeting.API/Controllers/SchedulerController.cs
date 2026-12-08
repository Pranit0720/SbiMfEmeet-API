using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.Scheduler;
using SBIMF.eMeeting.DTO.Transaction.Scheduler;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulerController : ControllerBase
    {
        private readonly SchedulerComponent _schedulerComponent;

        public SchedulerController(SchedulerComponent schedulerComponent)
        {
            _schedulerComponent = schedulerComponent;
        }

        [AllowAnonymous]
        [HttpPost("CreateOrUpdateScheduler")]
        public async Task<IActionResult> CreateOrUpdateScheduler([FromBody] SchedulerDTO request)
        {
           return Ok(await _schedulerComponent.CreateOrUpdateSchedulerAsync(request));
           
        }

        [AllowAnonymous]
        [HttpGet("GetSchedulerInfoByEntityId/{entityId}")]
        public async Task<IActionResult> GetSchedulerInfoByEntityId(Guid entityId)
        {
            return Ok(await _schedulerComponent.GetSchedulerInfoByEntityIdAsync(entityId));
        }
    }
}
