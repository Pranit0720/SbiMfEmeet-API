using SBIMF.eMeeting.DTO.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Master.UserMaster
{
    public interface IUserMasterRepository
    {
        Task<Tuple<bool, string, List<UserDto>>> GetAllUserDetailsByEntityAsync(Guid entityId);
        Task<Tuple<bool, string>> InsertUserDetails(UserCreateDto user);
        Task<Tuple<bool, string>> UpdateUserDetails(UserUpdateDto user);
        Task<Tuple<bool, string, UserGetById?>> GetUserByUserNameAsync(Guid UserId);
        Task<Tuple<bool, string>> DeleteUserByIdAsync(Guid userId);
        Task<Tuple<bool, string, List<UserDto>?>> GetAllCheckerDetailsByEntityIdAsync(Guid entityId);
        Task<Tuple<bool, string>> DeleteMultipleUsersByIds(string userIds, Guid deletedBy);
            
        Task<Tuple<bool, string, List<UserDto>>> GetAllUserDetailsAsync();
        Task<Tuple<bool, string, List<UserDto>>> GetAllActiveUserDetailsAsync();
        Task<Tuple<bool, string, List<UserForForumDto>>> GetUsersForUserForumByEntityAsync(Guid entityId);
        Task<Tuple<bool, string, List<UserForForumDto>>> GetAllCheckersByEntityAndForumAsync(Guid entityId, Guid forumId);

        Task<Tuple<bool, string, List<UserByForumAceessDto>>> GetUsersByForumAccessAsync(Guid forumId);
        Task<(bool IsSuccess, string Message, List<UserEmailNotificationDto>? Data)> GetUsersByEmailNotificationsAsync(Guid forumId);

    }
}   
