using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.PhotoGallery;
using SBIMF.eMeeting.Business.Components.Transaction.PolicyMaster;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.Transaction.PolicyMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PolicyMasterController : ControllerBase
    {
        private readonly PolicyMasterComponent _policyMasterComponent;
        public PolicyMasterController(PolicyMasterComponent policyMasterComponent)
        {
            _policyMasterComponent = policyMasterComponent;
        }
        [HttpGet("GetAllPolicyMaster")]
        public async Task<IActionResult> GetAllPolicyMaster(Guid entityId, int pageSize = 10, int pageIndex = 0)
        {
            var response = await _policyMasterComponent.GetAllPolicyMasterAsync(entityId, pageSize, pageIndex);
            return Ok(response);
        }

        [HttpPost("AddPolicyMaster")]
        public async Task<IActionResult> AddPolicyMaster([FromBody] PolicyMasterCreateDto dto)
        {
            var (isSuccess, message) = await _policyMasterComponent.AddPolicyMasterAsync(dto);

            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message
            };
            return Ok(result);
        }


        [HttpPost("UpdatePolicyMaster")]
        public async Task<IActionResult> UpdatePhotoGallery(PolicyMasterUpdateDto dto)
        {
            var (isSuccess, message) = await _policyMasterComponent.UpdatePolicyMasterAsync(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }


        [HttpPost("DeletePolicyMaster")]
        public async Task<IActionResult> DeletePolicyMaster(PolicyMasterDeleteDto dto)
        {
            var (isSuccess, message) = await _policyMasterComponent.DeletePolicyMasterAsync(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }

        [HttpGet("GetPolicyMasterById")]
        public async Task<IActionResult> GetPolicyMasterById(Guid policyId)
        {
            var (isSuccess, message, policy) = await _policyMasterComponent.GetPolicyMasterByIdAsync(policyId);

            if (isSuccess && policy != null)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = policy
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }



    }
}
