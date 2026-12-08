using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components
{
    public class ForumComponent
    {
        private readonly IForumRepository _forumRepository;
        private readonly CommonComponent _commonComponent;

        public ForumComponent(IForumRepository forumRepository, CommonComponent commonComponent)
        {
            _forumRepository = forumRepository;
            _commonComponent = commonComponent;
        }

        public async Task<Tuple<bool, string>> CreateForumFromForm(ForumFormDto formDto)
        {

            var defaultCheckerGuid = Guid.Parse("00000000-0000-0000-0000-000000000000");

            var request = new ForumCreateRequestDTO
            {
                ForumName = formDto.ForumName,
                EntityID = formDto.EntityID,
                CreatedBy = formDto.CreatedBy,
                UpdatedBy = formDto.UpdatedBy,
                ForumShortName = formDto.ForumShortName ?? string.Empty,
                ForumChecker = formDto.SendToChecker == true
                    ? formDto.ForumChecker ?? defaultCheckerGuid
                    : defaultCheckerGuid,
                IsEnable = formDto.SendToChecker == true ? false : true,
                MembersInfo = formDto.MembersInfo ?? string.Empty,
                SendToChecker = formDto.SendToChecker == true ? "Pending" : "Approved"
            };

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().ForamMaster);
            
            //_commonComponent.EncryptOnlyStringFields(request);

            _commonComponent.EncryptAllFieldsExcept(request, skipFields);

            return await _forumRepository.AddForumAsync(request);
        }

        public async Task<(bool IsSuccess, string Message, List<ForumAccessResponseDto>? Data)> GetForumAccess(GetForumByUserAccessRequestDto request)
        {
            var(isSuccess, message, forums)  = await _forumRepository.GetForumAccessByIdAsync(request.UserId, request.EntityId);

            if (forums != null)
            {
                _commonComponent.DecryptOnlyStringFields(forums);
            }

            return (isSuccess, message, forums);
        }


        public async Task<(bool IsSuccess, string Message, ForumDetailsResponseDto? Data)> GetForumByIdAsync(Guid forumId)
        {
            var result = await _forumRepository.GetForumByIdAsync(forumId);

            if (result.IsSuccess && result.Data != null)
            {
                _commonComponent.DecryptOnlyStringFields(result.Data);
            }

            return result;
        }


        public async Task<(bool IsSuccess, string Message)> UpdateForumFromFormAsync(ForumUpdateFormDto formDto)
        {
            var defaultCheckerGuid = Guid.Parse("00000000-0000-0000-0000-000000000000");

            var request = new ForumUpdateRequestDto
            {
                ForumId = formDto.ForumId,
                ForumName = formDto.ForumName,
                EntityID = formDto.EntityID,
                UpdatedBy = formDto.UpdatedBy,
                ForumShortName = formDto.ForumShortName ?? string.Empty,
                ForumChecker = formDto.SendToChecker == true
                    ? (formDto.ForumChecker ?? defaultCheckerGuid)
                    : defaultCheckerGuid,
                IsEnable = formDto.SendToChecker == true ?false:true,
                MembersInfo = formDto.MembersInfo ?? string.Empty,
                SendToChecker = formDto.SendToChecker == true ? "Pending" : "Approved"
            };

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().ForamMaster);
            _commonComponent.EncryptAllFieldsExcept(request, skipFields);

            return await _forumRepository.UpdateForumByIdAsync(request);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteForumAsync(DeleteForumDTO dto)
        {
            return await _forumRepository.DeleteForumByIdAsync(dto);
        }

        public async Task<(bool IsSuccess, string Message, List<ForumDetailsDTO>? Forums)> GetForumDetailsByEntityIdAsync(Guid entityId)
        {
            var (isSuccess, message, forums) = await _forumRepository.GetForumDetailsByEntityIdAsync(entityId);
            if (forums != null)
            {
                _commonComponent.DecryptOnlyStringFields(forums);
            }
            return (isSuccess, message, forums);
        }
        public async Task<Tuple<bool,string>> DeleteSelectedForumsAsync(DeleteSeletedForumsRequestDTO dto)
        {
            //if (!dto.ForumIds.StartsWith(",")) dto.ForumIds = "," + dto.ForumIds;
            //if (!dto.ForumIds.EndsWith(",")) dto.ForumIds = dto.ForumIds + ",";
            return await _forumRepository.DeleteSelectedForumByIdAsync(dto.ForumIds,dto.DeletedBy);
        }



    }

}
