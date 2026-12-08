using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Business.Components.IpadApi.SharedComponent;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SharedNotingController : ControllerBase
    {
        private readonly SharedNotingComponent _sharedNotingComponent;
        public SharedNotingController(SharedNotingComponent sharedNotingComponent)
        {
            _sharedNotingComponent = sharedNotingComponent; 
        }
        [HttpGet("GetSharedNotingByUserId")]
        public async Task<IActionResult> GetSharedNotingByUserId(Guid userId)
        {
            var result = await _sharedNotingComponent.GetSharedNotingByUserId(userId);

            var results = new ApiResponse<List<SharedNotingDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };
            return Ok(results);
        }
    }
}
