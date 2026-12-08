using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumAccessRight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Master.ForumAccessRight
{
    public interface IForumAccessRightRepository
    {
        Task<Tuple<bool, string, List<UserForumDto>?>> GetUserForumByEntityAsync(Guid entityId);
        Task<ApiResponse<object>> InsertUserForumsAsync(InsertUserForumDto request);
        Task<ApiResponse<List<ForumAccessDto>>> GetForumAccessByUserAsync(Guid userId, Guid entityId);
        Task<ApiResponse<object>> UpdateForumAccessAsync(UpdateForumAccessRequestDto request);
        Task<ApiResponse<object>> DeleteUserForumByIdAsync(DeleteUserForumRequest request);
    }
}
