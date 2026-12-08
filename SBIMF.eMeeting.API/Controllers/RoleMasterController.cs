using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Master;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.UserMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleMasterController : ControllerBase
    {
        private readonly RoleMasterComponent _roleMasterComponent;

        public RoleMasterController(RoleMasterComponent roleMasterComponent)
        {
            _roleMasterComponent = roleMasterComponent;
        }

        [HttpGet("getAllrolesByEntityId")]
        public async Task<IActionResult> GetAllRolls([FromQuery] Guid entityId)
        {
            var (rolls, isSuccess, message) = await _roleMasterComponent.GetAllRolesAsync(entityId);

            var response = new ApiResponse<List<RollDetailsDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = rolls?.ToList() ?? new List<RollDetailsDto>()
            };
            return Ok(response);
            
        }

        [HttpGet("getAllrole")]
        public async Task<IActionResult> GetAllRole()
        {
            var (rolls, isSuccess, message) = await _roleMasterComponent.GetAllRole();

            var response = new ApiResponse<List<RollDetailsDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = rolls?.ToList() ?? new List<RollDetailsDto>()
            };
            return Ok(response);

        }

        [HttpGet("getroleDetailsByUserId")]
        public async Task<IActionResult> GetRoleDetais([FromQuery] Guid userId)
        {
            var result = await _roleMasterComponent.GetRoleDetaisByUserId(userId);

            if (!result.Item1)
            {
                return Ok(new
                {
                    success = result.Item1,
                    Message = result.Item2
                });
            }
            return Ok(new
            {
                success = result.Item1,
                Message = result.Item2,
                data = result.Item3
            });
        }

        [HttpGet("GetRollById")]
        public async Task<IActionResult> GetRollById([FromQuery]Guid rollMasterId)
        {
            var result = await _roleMasterComponent.GetRollByIdAsync(rollMasterId);

            var response = new ApiResponse<GetRollByIdDTO>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = result.Roll ?? new GetRollByIdDTO()
            };

            return Ok(response);
        }
        [HttpPost("GetRollsByUserIdAndEntityId")]
        public async Task<IActionResult> GetRollsByUserAndEntity([FromBody] UserIdAndEntityIdDTO dto)
        {
            var result = await _roleMasterComponent.GetRollsByUserIdAndEntityId(dto.UserId, dto.EntityId);

            return Ok(new ApiResponse<GetRollByUserIdAndEntityIdDTO>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data= result.Data
            });
            
        }

        [HttpPost("InsertRoll")]
        public async Task<IActionResult> InsertRoll([FromBody] InsertRollDto dto)
        {
            var result = await _roleMasterComponent.InsertRollAsync(dto);

           
                return Ok(new
                {
                    success = result.Item1,
                    message = result.Item2
                });
           
            
        }
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateRollDto dto)
        {
            var result = await _roleMasterComponent.UpdateRollAsync(dto);

            return Ok(new
            {
                success = result.Item1,
                message = result.Item2
            });
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteRollRequestDto dto)
        {
            var result = await _roleMasterComponent.DeleteRollAsync(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2
            });
        }
        [HttpPost("delete-selected")]
        public async Task<IActionResult> DeleteSelectedRolls([FromBody] DeleteSelectedRollsRequestDto dto)
        {
            var result = await _roleMasterComponent.DeleteSelectedRollsAsync(dto);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = result.Item1,
                Message = result.Item2
            });
        }


    }
}
