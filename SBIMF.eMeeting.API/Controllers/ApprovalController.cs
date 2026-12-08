using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Approval;
using SBIMF.eMeeting.DTO.Approval;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly ApprovalComponent _approvalComponent;

        public ApprovalController(ApprovalComponent approvalComponent)
        {
            _approvalComponent = approvalComponent;
        }

        [HttpPost("GetAllUnapprovedForum")]
        public async Task<IActionResult> GetAllUnapprovedForum([FromBody] GetCheckerId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetAllUnapprovedForumAsync(dto.CheckerId);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        [HttpPost("GetUnApprovedMeeting")]
        public async Task<IActionResult> GetUnapprovedMeetings([FromBody] GetCheckerId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetUnapprovedMeetingsAsync(dto.CheckerId);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        [HttpPost("GetUnapprovedUser")]
        public async Task<IActionResult> GetAllUnapprovedUsers([FromBody] GetCheckerId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetAllUnapprovedUsersAsync(dto.CheckerId);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        [HttpPost("GetUnapprovedNotice")]
        public async Task<IActionResult> GetAllUnapprovedNotices(GetuserId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetAllUnapprovedNoticesAsync(dto.UserId);
            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


        [HttpPost("GetUnapprovedAgenda")]
        public async Task<IActionResult> GetMeetingIdOfUnapprovedAgenda(GetuserId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetMeetingIdOfUnapprovedAgendaAsync(dto.UserId);
            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


        [HttpPost("GetUnapprovedMinutes")]
        public async Task<IActionResult> GetUnapprovedMinutes([FromBody] GetuserId dto)
        {
            var (isSuccess, message, data) = await _approvalComponent.GetUnapprovedMinutesAsync(dto.UserId);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


        [HttpPost("GetApproveReject")]
        public async Task<IActionResult> ApproveReject([FromBody] ApproveRejectRequest request)
        {
            //if (string.IsNullOrWhiteSpace(request.Transaction) || string.IsNullOrWhiteSpace(request.Action))
            //    return BadRequest(new { Message = "Transaction and Action are required fields." });

            var(isSuccess, message) = await _approvalComponent.GetApproveOrRejectAsync(request);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }

        [HttpPost("GetPendingDetails")]
        public async Task<IActionResult> GetPendingDetails([FromBody] GetPendingDetailsRequestDto request)
        {
            var result = await _approvalComponent.GetPendingDetailsAsync(request);

            if (result.Item1)
                return Ok(new { IsSuccess = true, message = result.Item2, data = result.Item3 });

            return Ok(new { IsSuccess = false, message = result.Item2 });
        }

    }

}
