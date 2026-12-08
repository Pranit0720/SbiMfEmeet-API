using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface.Approval;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.Notice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Business.Components.Approval
{
    public class ApprovalComponent
    {
        private readonly IAppovalRepository _appovalRepository;
        private readonly CommonComponent _commonComponent;

        public ApprovalComponent(CommonComponent commonComponent, IAppovalRepository appovalRepository)
        {
            _commonComponent = commonComponent;
            _appovalRepository = appovalRepository;
        }

        public async Task<Tuple<bool, string, List<UnapprovedForumDto>?>> GetAllUnapprovedForumAsync(Guid checkerId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingForum);
            var result = await _appovalRepository.GetAllUnapprovedForumAsync(checkerId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedForumDto>?>(true, result.Item2, data);
        }

        public async Task<Tuple<bool, string, List<UnapprovedMeetingResponseDto>?>> GetUnapprovedMeetingsAsync(Guid checkerId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingMeeting);
            var result = await _appovalRepository.GetUnapprovedMeetingsAsync(checkerId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedMeetingResponseDto>?>(true, result.Item2, data);
        }

        public async Task<Tuple<bool, string, List<UnapprovedUserDto>>> GetAllUnapprovedUsersAsync(Guid checkerId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingUsers);
            var result = await _appovalRepository.GetAllUnapprovedUsersAsync(checkerId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedUserDto>?>(true, result.Item2, data);
        }

        public async Task<Tuple<bool, string, List<UnapprovedAgendaMeetingDto>?>> GetMeetingIdOfUnapprovedAgendaAsync(Guid userId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingAgenda);
            var result = await _appovalRepository.GetMeetingIdOfUnapprovedAgendaAsync(userId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedAgendaMeetingDto>?>(true, result.Item2, data);
        }
        public async Task<Tuple<bool, string, List<UnapprovedMinuteDto>?>> GetUnapprovedMinutesAsync(Guid userId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingMinute);
            var result = await _appovalRepository.GetUnapprovedMinutesAsync(userId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedMinuteDto>?>(true, result.Item2, data);
        }  

        public async Task<Tuple<bool, string, List<UnapprovedNoticeDto>?>> GetAllUnapprovedNoticesAsync(Guid userId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingNotice);
            var result = await _appovalRepository.GetAllUnapprovedNoticesAsync(userId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);
            return new Tuple<bool, string, List<UnapprovedNoticeDto>?>(true, result.Item2, data);
        }

        
        public async Task<Tuple<bool, string >> GetApproveOrRejectAsync(ApproveRejectRequest dto)
        {
            var result = await _appovalRepository.ApproveOrRejectAsync(dto);
            return new Tuple<bool, string>(true, result.Item2);
        }


        public async Task<Tuple<bool, string, PendingDetailsResponseDto?>> GetPendingDetailsAsync(GetPendingDetailsRequestDto request)
        {
            // Define which fields to skip for decryption (encrypted fields).
            var skipFieldsUser = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingUserDto);
            var skipFieldsForum = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingForumDto);
            var skipFieldsMeeting = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingMeetingDto);
            var skipFieldsAgenda = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingAgendaDto);
            var skipFieldsMinute = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingMinuteDto);
            var skipFieldsNotice = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetPendingNoticeDto);

            // Call to the repository to fetch data (this will return a tuple).
            var result = await _appovalRepository.GetPendingDetailsAsync(request);

            // Decrypt the necessary fields for each category:
            var users = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Users, skipFieldsUser);
            var forums = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Forums, skipFieldsForum);
            var meetings = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Meetings, skipFieldsMeeting);
            var agendas = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Agendas, skipFieldsAgenda);
            var minutes = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Minutes, skipFieldsMinute);
            var notices = _commonComponent.DecryptAllFieldsExcept(result.Item3?.Notices, skipFieldsNotice);

            // Return the decrypted response.
            var decryptedResponse = new PendingDetailsResponseDto
            {
                Users = users,
                Forums = forums,
                Meetings = meetings,
                Agendas = agendas,
                Minutes = minutes,
                Notices = notices
            };

            return new Tuple<bool, string, PendingDetailsResponseDto?>(true, result.Item2, decryptedResponse);
        }


    }
}
