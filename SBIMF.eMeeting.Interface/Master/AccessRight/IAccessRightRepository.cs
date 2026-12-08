using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface
{
    public interface IAccessRightRepository
    {
        Task<(bool IsSuccess, string Message, List<AccessRightUserDTO> Users)> GetUsersByAccessRightByEntityIdAsync(Guid entityId);

        Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetUsersByEntityIdNewAsync(Guid entityId);
        Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetAllUsersForAccessRightAsync();
        Task<(bool IsSuccess, string Message, AccessRightDTO Access)> GetAccessRightByUserAndEntityAsync(Guid userId, Guid entityId);
        Task<(bool IsSuccess, string Message)> InsertAccessRightAsync(AccessRightInsertDto dto);
        Task<(bool IsSuccess, string Message)> UpdateAccessRightAsync(AccessRightUpdateDto dto);
        Task<(bool IsSuccess, string Message)> DeleteAccessRightAsync(AccessRightDeleteDto dto);
        Task<(bool IsSuccess, string Message, List<UserForInsertAccessDto> Data)> GetUsersForAccessRightAsync(Guid entityId);
        Task<(bool Success, string Message, AccessRightDetailsDto Data)> GetAccessRightDetailsByIdAsync(Guid AccessRightId);
        Task<Tuple<bool, string>> DeleteSelectedAccessRightsAsync(DeleteAccessRightsRequest request);
    }
}
