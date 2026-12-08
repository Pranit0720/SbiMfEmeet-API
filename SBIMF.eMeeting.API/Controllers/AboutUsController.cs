using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Master.UserMasterComponent;
using SBIMF.eMeeting.Business.Components.Transaction;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class AboutUsController : ControllerBase
    {
        private readonly AboutUsComponent _aboutUsComponent;

        public AboutUsController(AboutUsComponent aboutUsComponent)
        {
            _aboutUsComponent = aboutUsComponent;
        }

        /// <summary>
        /// Get AboutUs by EntityId
        /// </summary>
        [HttpGet("GetByEntityId")]
        public async Task<IActionResult> GetByEntityId([FromQuery]Guid entityId)
        {
            var (isSuccess, message, aboutdata) = await _aboutUsComponent.GetByEntityId(entityId);
            var result = new ApiResponse<AboutUsDTO>
            {
                IsSuccess=isSuccess,
                Message=message,
                Data=aboutdata

            };
            return Ok(result);
            //if (!isSuccess)
            //{
            //    return Ok(new { success = false, message });
            //}

            //return Ok(new { success = true, message, data = aboutdata });
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert([FromBody] CreateAboutUsDto aboutUsDto)
        {
            var (isSuccess, message) = await _aboutUsComponent.Insert(aboutUsDto);
            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message,
            };

            return Ok(result);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateAboutUsDto aboutUsDto)
        {
            var (isSuccess, message) = await _aboutUsComponent.Update(aboutUsDto);

            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message,
            };

            return Ok(result);

        }


        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int aboutUsId)
        {
            var (isSuccess, message) = await _aboutUsComponent.Delete(aboutUsId);

            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message,
            };

            return Ok(result);
        }


        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new InvalidOperationException("Testing error logging middleware!");
        }



    }
}
