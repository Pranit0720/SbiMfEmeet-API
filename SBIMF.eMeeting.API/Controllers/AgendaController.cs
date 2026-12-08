using Azure.Core;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.MasterAgenda;
using SBIMF.eMeeting.Business.Components.Transaction.Meeting;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using static SBIMF.eMeeting.DTO.Transaction.MasterAgenda.AgendaApprovalDto;

namespace SBIMF.eMeeting.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendaController : ControllerBase
    {
        private readonly AgendaComponent _agendaComponent;
        private readonly IValidator<AgendaCreateRequestDTO> _agendaCreateValidator;
        private readonly IValidator<UpdateAgendaDto> _agendaUpdateValidator;

        public AgendaController(AgendaComponent agendaComponent, IValidator<UpdateAgendaDto> agendaUpdateValidator, IValidator<AgendaCreateRequestDTO> agendaCreateValidator)
        {
            _agendaComponent = agendaComponent;
            _agendaUpdateValidator = agendaUpdateValidator;
            _agendaCreateValidator = agendaCreateValidator;
        }

        [HttpPost("InsertAgenda")]
        public async Task<IActionResult> InsertMasterAgenda([FromBody] AgendaCreateRequestDTO request)
        {
            var validationResult = await _agendaCreateValidator.ValidateAsync(request);

            if(!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                string combinedMessage = string.Join(Environment.NewLine, errors);
                return Ok(new
                {
                    IsSuccess = false,
                    Message = combinedMessage
                });
            }


            var (isSuccess, message, agendaId) = await _agendaComponent.InsertAgendaMaster(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }


            return Ok(new { IsSuccess = true, Message = message, Data = agendaId });

        }


        [HttpPost("get-all-master-agendas")]
        public async Task<IActionResult> GetAllMasterAgendas([FromBody] MasterAgendaRequestDTO dto)
        {
            var (isSuccess, message, meetingId) = await _agendaComponent.GetAllMasterAgendasAsync(dto);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }


            return Ok(new { IsSuccess = true, Message = message, Data = meetingId });
        }

        [HttpGet("GetMasterAgendaById/{agendaId}")]
        public async Task<IActionResult> GetAgendaDetails(Guid agendaId)
        {
            var (isSuccess, message, meetingId) = await _agendaComponent.GetMasterAgendaByIdAsync(agendaId);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }


            return Ok(new { IsSuccess = true, Message = message, Data = meetingId });
        }

        [HttpGet("GetApproveAgendaDetailsByMeetingIdAndUserId/{meetingId}/{userId}")]
        public async Task<IActionResult> GetApproveAgendaDetailsByMeetingIdAndUserId(Guid meetingId, Guid userId)
        {
            var result = await _agendaComponent.GetApproveAgendaDetailsByMeetingIdAndUserId(meetingId, userId);

            return Ok(new ApiResponse<List<ApproveAgendaDTO>?>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            });
        }


        [HttpPost("deleteMasterAgenda")]
        public async Task<IActionResult> DeleteMasterAgenda([FromBody] DeleteMasterAgendaRequestDto request)
        {
            var result = await _agendaComponent.DeleteMasterAgendaAsync(request);

            if (!result.Item1) // if isSuccess = false
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }


        [HttpPost("UpdateMasterAgenda")]
        public async Task<IActionResult> UpdateMeeting([FromBody] UpdateAgendaDto request)
        {

            var (isSuccess, message) = await _agendaComponent.UpdateMasterAgendaAsync(request);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message });
        }


        [HttpPost("MasterAgendaTitles")]
        public async Task<IActionResult> GetAgendaTitles([FromBody] AgendaRequestTitleDto dto)
        {
            var (isSuccess, message, data) = await _agendaComponent.GetAllAgendaTitlesAsync(dto);


            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = data });
        }



        [HttpPost("GetMeetingAgenda")]
        public async Task<IActionResult> getMeetingAgendaBase([FromBody] MeetingAgendaRequestDTO dto)
        {
            var (isSuccess, message, data) = await _agendaComponent.GetMeetingAndAgendaAsync(dto);


            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = data });
        }

      
        // sub agenda

        [HttpPost("SubAgendabyparentId")]
        public async Task<IActionResult> GetSubAgenda([FromBody] Guid parentAgendaId)
        {
            var (isSuccess, message, data) = await _agendaComponent.GetSubAgendaAsync(parentAgendaId);

            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }
            return Ok(new ApiResponse<List<SubAgendaDto>>
            {
                IsSuccess=isSuccess,
                Message=message,
                Data=data
            });
            //return Ok(new { IsSuccess = true, Message = message, Data = data });
        }

        [HttpPost("GetAgendaBymeetingId")]
        public async Task<IActionResult> GetAgendaByMeeting([FromBody] Guid meetingId)
        {
            var (isSuccess, message, data) = await _agendaComponent.GetAgendaByMeetingIdAsync(meetingId);
            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = data });
        }


        [HttpPost("updateAgendaOrder")]
        public async Task<IActionResult> UpdateAgendaOrder([FromBody] UpdateAgendaOrderRequest request)
        {
            var result = await _agendaComponent.UpdateAgendaOrderAsync(request);

            if (!result.Item1) // if isSuccess = false
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }


        [HttpPost("getagendaByMeetingidForPublish")]
        public async Task<IActionResult> GetAgendaByMeetingIdToPublish([FromBody] GetpublishAgendaByMettingId dto)
        {
            var (isSuccess, message, data) = await _agendaComponent.GetAgendaByMeetingIdToPublishAsync(dto);
            if (!isSuccess)
            {
                return Ok(new { IsSuccess = false, Message = message });
            }

            return Ok(new { IsSuccess = true, Message = message, Data = data });
        }


        [HttpPost("publish")]
        public async Task<IActionResult> PublishAgenda([FromBody] PublishAgendasRequestDto request)
        {
            var result = await _agendaComponent.PublishAgendaAsync(request);

            if (!result.Item1) 
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }

        [HttpPost("UpdateAgendaChecker")]
        public async Task<IActionResult> UpdateAgendaChecker([FromBody] UpdateAgendaCheckerRequestDto dto)
        {
            var result = await _agendaComponent.UpdateAgendaCheckerAsync(dto);

            if (!result.Item1)
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }


        [HttpPost("GetAgendaByMeetingIdAndChecker")]
        public async Task<IActionResult> GetAgendaByMeetingIdAndChecker([FromBody] GetAgendaByMeetingIdAndCheckerRequestDto request)
        {
            var result = await _agendaComponent.GetAgendaByMeetingIdAndCheckerAsync(request);

            if (result.Item1)
                return Ok(new { IsSuccess = true, message = result.Item2, data = result.Item3 });

            return Ok(new { IsSuccess = false, message = result.Item2 });
        }

    }
}
