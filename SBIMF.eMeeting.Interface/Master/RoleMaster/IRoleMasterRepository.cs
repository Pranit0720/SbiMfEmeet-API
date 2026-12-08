using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface
{
    public interface IRoleMasterRepository
    {
        Task<Tuple<bool, string, RoleDto?>> GetRolesByUserIdAsync(Guid userId);
        Task<(List<RollDetailsDto>? Rolls, bool IsSuccess, string Message)> GetAllRollsAsync(Guid entityId);
        Task<(List<RollDetailsDto>? Rolls, bool IsSuccess, string Message)> GetAllRole();
        Task<(GetRollByIdDTO? Roll, bool IsSuccess, string Message)> GetRollByIdAsync(Guid rollMasterId);
        Task<ApiResponse<GetRollByUserIdAndEntityIdDTO>> GetRollsByUserIdAndEntityIdAsync(Guid userId, Guid entityId);
        Task<Tuple<bool, string>> InsertRollAsync(InsertRollDto dto);
        Task<Tuple<bool, string>> UpdateRollAsync(UpdateRollDto dto);
        Task<Tuple<bool, string>> DeleteRollByIdAsync(DeleteRollRequestDto dto);
        Task<Tuple<bool, string>> DeleteSelectedRollsAsync(DeleteSelectedRollsRequestDto dto);
    }
}
