using AutoMapper;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.Interface;
using SBIMF.eMeeting.Interface.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components
{
    public class AccessRightComponent
    {
        private readonly CommonComponent _commoncomponent;

        private readonly IAccessRightRepository _accessRightRepository;

        private readonly IMapper _mapper;

        public AccessRightComponent( CommonComponent commoncomponent,IAccessRightRepository accessRightRepository)
        {
            _commoncomponent = commoncomponent;
            _accessRightRepository = accessRightRepository;
        }


        public async Task<(bool IsSuccess, string Message, List<AccessRightUserDTO> Users)> GetUsersByEntityIdAsync(Guid entityId)
        {
            var userList= await _accessRightRepository.GetUsersByAccessRightByEntityIdAsync(entityId);
            if (userList.Users != null){
                _commoncomponent.DecryptOnlyStringFields(userList.Users);
            }
            return userList;
        }
        public async Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetUsersWithAccessAsync(Guid entityId)
        {
            var userList = await _accessRightRepository.GetUsersByEntityIdNewAsync(entityId);
            if (userList.Users != null)
            {
                _commoncomponent.DecryptOnlyStringFields(userList.Users);
            }
            return userList;
        }
        public async Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetAllUsersWithAccessAsync()
        {
            var userList = await _accessRightRepository.GetAllUsersForAccessRightAsync();
            if (userList.Users != null)
            {
                _commoncomponent.DecryptOnlyStringFields(userList.Users);
            }
            return userList;
        }
        public async Task<(bool IsSuccess, string Message, AccessRightDTO Access)> GetAccessByUserAndEntityAsync(Guid userId, Guid entityId)
        {

            var userList = await _accessRightRepository.GetAccessRightByUserAndEntityAsync(userId, entityId);

            if (userList.Access != null)
            {
                _commoncomponent.DecryptOnlyStringFields(userList.Access);
            }
            return userList;
        }
        public async Task<(bool IsSuccess, string Message)> InsertAccessRightAsync(AccessRightInsertDto dto)
        {
            return await _accessRightRepository.InsertAccessRightAsync(dto);
        }
        public async Task<(bool IsSuccess, string Message)> UpdateAccessRightAsync(AccessRightUpdateDto dto)
        {
            return await _accessRightRepository.UpdateAccessRightAsync(dto);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAccessRightAsync(AccessRightDeleteDto dto)
        {
            return await _accessRightRepository.DeleteAccessRightAsync(dto);
        }
        public async Task<(bool, string, List<UserForInsertAccessDto>)> GetUsersForAccessRightAsync(Guid entityId)
        {
            var result= await _accessRightRepository.GetUsersForAccessRightAsync(entityId);
            if (result.Data != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Data);
            }
            return result;

        }

        public async Task<(bool Success, string Message, AccessRightDetailsDto Data)> GetAccessRightDetailsByIdAsync(Guid AccessRightId)
        {
            var result = await _accessRightRepository.GetAccessRightDetailsByIdAsync(AccessRightId);
            if (result.Data != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Data);
            }
            return result;
        }
        public async Task<Tuple<bool, string>> DeleteSelectedAccessRightsAsync(DeleteAccessRightsRequest request)
        {
            return await _accessRightRepository.DeleteSelectedAccessRightsAsync(request);
        }

    }
}
