using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.AgendaAccess;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.Meeting
{
    public class MeetingComponent
    {
        private readonly IMeetingRepository _meetingRepository;
        private readonly CommonComponent _commonComponent;
        public MeetingComponent(IMeetingRepository meetingRepository, CommonComponent commonComponent)
        {
            _meetingRepository = meetingRepository;
            _commonComponent = commonComponent;
        }

        public async Task<Tuple<bool, string, List<MeetingDTO>?>> GetAllMeetingsAsync()
        {
            var result = await _meetingRepository.GetAllMeetingsAsync();

            _commonComponent.DecryptOnlyStringFields(result.Item3);

            if (!result.Item1 || result.Item3 == null || !result.Item3.Any())
            {
                return new Tuple<bool, string, List<MeetingDTO>?>(false, result.Item2, null);
            }


            return new Tuple<bool, string, List<MeetingDTO>?>(true, result.Item2, result.Item3);
        }


        public async Task<Tuple<bool, string,Guid?>> InsertMeeting(MeetingCreateRequestDTO meeting)
        {

           /* var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().Meeting);
            _commonComponent.EncryptAllFieldsExcept(meeting, skipFields);
*/
            //var result = await _meetingRepository.AddMeetingAsync(meeting);

            var Encresult = _commonComponent.EncryptOnlyStringFields(meeting);

            var result = await _meetingRepository.AddMeetingAsync(Encresult);

            return new Tuple<bool, string,Guid?>(result.Item1, result.Item2,result.Item3);
        }

        public async Task<Tuple<bool, string, MeetingSimpleDTOGetByID?>> GetMeetingByIdAsync(Guid meetingId)
        {
            var result = await _meetingRepository.GetMeetingByIdAsync(meetingId);
            _commonComponent.DecryptOnlyStringFields(result.Item3);

            if (!result.Item1 || result.Item3 == null)
            {
                return new Tuple<bool, string, MeetingSimpleDTOGetByID?>(false, result.Item2, null);
            }
            //return result;

            return new Tuple<bool, string, MeetingSimpleDTOGetByID?>(true, result.Item2, result.Item3);

        }


        public async Task<Tuple<bool, string>> UpdateMeetingAsync(MeetingUpdateRequestDTO dto)
        {
            var encResult = _commonComponent.EncryptOnlyStringFields(dto);
            var result = await _meetingRepository.UpdateMeetingAsync(encResult);
            //return new Tuple<bool, string, Guid?>(result.Item1, result.Item2, result.Item3);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }


        public async Task<Tuple<bool, string>> DeleteMeetingAsync(Guid meetingId)
        {
            var result = await _meetingRepository.DeleteMeetingAsync(meetingId);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }
        public async Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForDraftMinutesAsync(Guid forumId)
        {
            var result = await _meetingRepository.GetMeetingsForDraftMinutesAsync(forumId);
            _commonComponent.DecryptOnlyStringFields(result.Data);
            return result;
        }


        public async Task<Tuple<bool, string, List<MeetingDto>>> GetMeetingsByUserAccessAsync(GetMeetingByUserAccessRequestDto request)
        {
            var result =  await _meetingRepository.GetMeetingsByUserAccessAsync(request);

            _commonComponent.DecryptOnlyStringFields(result.Item3);

            if (!result.Item1 || result.Item3 == null || !result.Item3.Any())
            {
                return new Tuple<bool, string, List<MeetingDto>?>(false, result.Item2, null);
            }


            return new Tuple<bool, string, List<MeetingDto>?>(true, result.Item2, result.Item3);

        }
        public async Task<ApiResponse<List<MeetingDetailsDto>>> GetMeetingDetailsByForumIdAsync(Guid forumId)
        {
            var result = await _meetingRepository.GetMeetingDetailsByForumIdAsync(forumId);
            _commonComponent.DecryptOnlyStringFields(result.Data);

            return result;
        }


    }

}
