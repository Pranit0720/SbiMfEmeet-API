using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumAccessRight;
using SBIMF.eMeeting.Interface;
using SBIMF.eMeeting.Interface.Master.ForumAccessRight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components
{
    public class ForumAccessRightComponent
    {
        private readonly IForumAccessRightRepository _forumAccessRightRepository;
        private readonly CommonComponent _commoncomponent;

        public ForumAccessRightComponent(CommonComponent commoncomponent, IForumAccessRightRepository forumAccessRightRepository)
        {

            _commoncomponent = commoncomponent;
            _forumAccessRightRepository = forumAccessRightRepository;
        }


        public async Task<Tuple<bool, string, List<UserForumDto>?>> GetUserForumByEntityAsync(Guid entityId)
        {
            var result= await _forumAccessRightRepository.GetUserForumByEntityAsync(entityId);
            if (result.Item3 != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Item3);
            }
            return new Tuple<bool, string, List<UserForumDto>?>(result.Item1, result.Item2, result.Item3);
        }
        public async Task<ApiResponse<object>> InsertForumAccessRight(InsertUserForumDto dto)
        {
            var result = await _forumAccessRightRepository.InsertUserForumsAsync(dto);
            return new ApiResponse<object>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message
            };
        }
        public async Task<ApiResponse<List<ForumAccessDto>>> GetForumAccessByUserAsync(Guid userId, Guid entityId)
        {
            var result= await _forumAccessRightRepository.GetForumAccessByUserAsync(userId, entityId);
            if (result.Data != null)
            {
                _commoncomponent.DecryptOnlyStringFields(result.Data);
            }
            return result;
        }

        public async Task<ApiResponse<object>> UpdateForumAccessAsync(UpdateForumAccessRequestDto request)
        {
            return await _forumAccessRightRepository.UpdateForumAccessAsync(request);
        }

        public async Task<ApiResponse<object>> DeleteUserForumByIdAsync(DeleteUserForumRequest request)
        {

                var response = await _forumAccessRightRepository.DeleteUserForumByIdAsync(request);
                return response;
           
        }

    }
}
