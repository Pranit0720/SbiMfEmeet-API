using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Master
{
    public class RoleMasterComponent
    {
        private readonly IRoleMasterRepository _roleMasterRepository;
        private readonly CommonComponent _commoncomponent;

        public RoleMasterComponent(CommonComponent commoncomponent,IRoleMasterRepository roleMasterRepository)
        {

            _commoncomponent = commoncomponent;
            _roleMasterRepository = roleMasterRepository;
        }

        public async Task<(List<RollDetailsDto> Rolls, bool IsSuccess, string Message)> GetAllRolesAsync(Guid entityId)
        {
            var result= await _roleMasterRepository.GetAllRollsAsync(entityId);
            if (result.Rolls != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Rolls);
            }
            return result;
        }

        public async Task<(List<RollDetailsDto> Rolls, bool IsSuccess, string Message)> GetAllRole()
        {
            var result = await _roleMasterRepository.GetAllRole();
            if (result.Rolls != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Rolls);
            }
            return result;
        }
        public async Task<Tuple<bool, string, RoleDto?>> GetRoleDetaisByUserId(Guid UserID)
        {
            var result= await _roleMasterRepository.GetRolesByUserIdAsync(UserID);
            if (result.Item3 != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Item3);
            }
            return result;

        }
        public async Task<(GetRollByIdDTO? Roll, bool IsSuccess, string Message)> GetRollByIdAsync(Guid rollMasterId)
        {
            var result = await _roleMasterRepository.GetRollByIdAsync(rollMasterId);

            if (result.Roll != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Roll);
            }

            return result;
        }
        public async Task<ApiResponse<GetRollByUserIdAndEntityIdDTO>> GetRollsByUserIdAndEntityId(Guid userId, Guid entityId)
        {
            var result = await _roleMasterRepository.GetRollsByUserIdAndEntityIdAsync(userId, entityId);

            if (result.Data != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Data);
            }

            return result;
        }

        public async Task<Tuple<bool, string>> InsertRollAsync(InsertRollDto dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);

            return await _roleMasterRepository.InsertRollAsync(dto);
        }

        public async Task<Tuple<bool, string>> UpdateRollAsync(UpdateRollDto dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);

            return await _roleMasterRepository.UpdateRollAsync(dto);
        }
        public async Task<Tuple<bool, string>> DeleteRollAsync(DeleteRollRequestDto dto)
        {
            return await _roleMasterRepository.DeleteRollByIdAsync(dto);
        }
        public async Task<Tuple<bool, string>> DeleteSelectedRollsAsync(DeleteSelectedRollsRequestDto dto)
        {
            return await _roleMasterRepository.DeleteSelectedRollsAsync(dto);
        }


    }
}
