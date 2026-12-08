using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.Circular;
using SBIMF.eMeeting.DTO.Transaction.Circular;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CircularResolutionController : ControllerBase
    {

        private readonly CircularResolutionComponent _CircularResolutioncomponent;

        public CircularResolutionController(CircularResolutionComponent circularResolutioncomponent)
        {
            _CircularResolutioncomponent = circularResolutioncomponent;
        }

        [HttpPost("insertCircularResolution")]
        public async Task<IActionResult> InsertCircularResolution([FromBody] InsertCircularResolutionRequestDto request)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (isSuccess, message) = await _CircularResolutioncomponent.InsertCircularResolutionAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }


        [HttpPost("GetCircularsByForumId")]
        public async Task<IActionResult> GetCircularsByForum([FromBody] GetCircularResolutionRequest dto)
        {
            var (isSuccess, message,circulars) = await _CircularResolutioncomponent.GetCircularResolutionsByForumIdAsync(dto);

            if (!isSuccess)
                return BadRequest(new { IsSuccess = isSuccess, Message = message });

            return Ok(new { IsSuccess = isSuccess, Message = message, Data = circulars });
        }


        [HttpPost("updateCircularResolution")]
        public async Task<IActionResult> UpdateCircularResolution([FromBody] UpdateCircularResolutionRequest request)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (isSuccess, message) = await _CircularResolutioncomponent.UpdateCircularResolutionAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }

        [HttpPost("GetCircularResolutionById")]
        public async Task<IActionResult> GetCircularResolutionDetails([FromBody] GetCircularByIdRequestDTO circular)
        {
            var (isSuccess, message, circulars) = await _CircularResolutioncomponent.GetDetailsAsync(circular);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message,Data = circulars });
        }

        [HttpPost("deleteCircularResolution")]
        public async Task<IActionResult> DeleteCircularResolutionDetails([FromBody] deleteCircularRequest request)
        {
            var (isSuccess, message) = await _CircularResolutioncomponent.DeleteCircularResolutionAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }
        [HttpGet("GetCircularResolutionDetailsWithFeedbackAsync/{circularResolutionId}")]
        public async Task<IActionResult> GetCircularResolutionDetails(Guid circularResolutionId)
        {
            return Ok(await _CircularResolutioncomponent.GetCircularResolutionDetailsWithFeedbackAsync(circularResolutionId));

           
        }
        [HttpGet("GetAllCircularResolutionForView/{id}")]
        public async Task<IActionResult> GetAllCircularResolutionForView(Guid id)
        {
            return Ok(await _CircularResolutioncomponent.GetAllCircularResolutionForViewAsync(id));

          
        }
        [HttpGet("GetAllByForumId")]
        public async Task<IActionResult> GetAllCircularResolutionByForumId([FromQuery] Guid forumId, [FromQuery] string year)
        {
            var response = await _CircularResolutioncomponent.GetAllCircularResolutionByForumIdAsync(forumId, year);
            return Ok(response); // Return data if successful
        }
    }
}
