using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.BOD;
using SBIMF.eMeeting.Data.Persistence.Transaction.BOD;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BODController : ControllerBase
    {
        private readonly BODComponent _bodComponent;
        private readonly BODRepository _bodRepository;

        public BODController(BODComponent bodComponent, BODRepository bodRepository)
        {
            _bodComponent = bodComponent;
            _bodRepository = bodRepository;
        }


        /// <summary>
        /// Get all Board of Directors Key Information by EntityId
        /// </summary>
        [HttpGet("GetAllKeyInfo")]
        public async Task<IActionResult> GetAllKeyInfo(Guid entityId)
        {
            var result = await _bodComponent.GetAllKeyInfoAsync(entityId);

            var results = new ApiResponse<List<BODDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };
            return Ok(results);
        }


        [HttpPost("add")]
        public async Task<IActionResult> AddKeyInfo([FromBody] BODCreateRequestDTO request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Invalid request payload.",
                    Data = null
                });
            }

            var result = await _bodComponent.AddKeyInfoAsync(request);

            if (!result.Item1)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = result.Item2,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                Message = result.Item2,
                Data = null
            });
        }


        [HttpPost("DeleteKeyInfo")]
        public async Task<IActionResult> DeleteKeyInfo([FromBody] BODDeleteRequestDTO request)
        {
            if (request.KeyInformationId == Guid.Empty)
                return BadRequest(new { success = false, message = "Invalid KeyInformationId." });

            var result = await _bodComponent.DeleteKeyInfoAsync(request);

            if (result.Item1)
                return Ok(new { IsSuccess = true, message = result.Item2 });
            else
                return BadRequest(new { IsSuccess = false, message = result.Item2 });
        }


        [HttpGet("detail/{keyInformationId}")]
        public async Task<IActionResult> GetKeyInfoById(Guid keyInformationId)
        {
            if (keyInformationId == Guid.Empty)
                return Ok(new { Success = false, Message = "Invalid KeyInformationId." });

            var result = await _bodComponent.GetKeyInfoByIdAsync(keyInformationId);

            //if (!result.Item1 || result.Data == null)
                //return NotFound(new { Success = result.IsSuccess, Message = result.Message });

            //return Ok(new
            //{
            //    Success = result.IsSuccess,
            //    Message = result.Message,
            //    Data = result.Data
            //});
            return Ok(new ApiResponse<BODDTO>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            });
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateKeyInfo([FromBody] BODUpdateRequestDTO request)
        {
            if (request == null || request.KeyInformationId == Guid.Empty)
            {
                return Ok(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Invalid request payload.",
                    Data = null
                });
            }

            var result = await _bodComponent.UpdateKeyInfoAsync(request);

            
            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = null
            });
        }
    }
    }
