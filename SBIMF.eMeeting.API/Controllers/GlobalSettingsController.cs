using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.GlobalSettings;
using SBIMF.eMeeting.Business.Components.Transaction.MarkAttendence;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.GlobalSettings;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GlobalSettingsController : ControllerBase
    {
        private readonly GlobalSettingsComponent _globalSettingsComponent;
        public GlobalSettingsController(GlobalSettingsComponent globalSettingsComponent)
        {
            _globalSettingsComponent = globalSettingsComponent;
        }

        [HttpGet("GetAllGlobalSettings")]
        public async Task<IActionResult> GetAllGlobalSettings(Guid entityId)
        {
            var (isSuccess, message, data) = await _globalSettingsComponent.GetAllGlobalSettings(entityId);
            var result = new ApiResponse<List<GlobalSettingsDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = data
            };
            return Ok(result);
        }

        [HttpGet("GetGlobalSettingsById")]
        public async Task<IActionResult> GetGlobalSettingsById(Guid globalSettingId)
        {
            var (isSuccess, message, data) = await _globalSettingsComponent.GetGlobalSettingsById(globalSettingId);
            var result = new ApiResponse<GlobalSettingsDTO>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = data
            };
            return Ok(result);
        }

        [HttpPost("UpdateGlobalSettings")]
        public async Task<IActionResult> UpdateGlobalSettings(UpdateGlobalSettingsDTO updateGlobalSettingsDTO)
        {
            var (isSuccess, message) = await _globalSettingsComponent.UpdateGlobalSettings(updateGlobalSettingsDTO);
            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message,
            };
            return Ok(result);
        }
    }
}
