using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Meeting
{
    public interface IMeetingRepository
    {
        Task<Tuple<bool, string, List<MeetingDTO>?>> GetAllMeetingsAsync();
        Task<Tuple<bool, string,Guid?>> AddMeetingAsync(MeetingCreateRequestDTO dto);
        Task<Tuple<bool, string, MeetingSimpleDTOGetByID?>> GetMeetingByIdAsync(Guid meetingId);
        Task<Tuple<bool, string>> UpdateMeetingAsync(MeetingUpdateRequestDTO dto);
        Task<Tuple<bool, string>> DeleteMeetingAsync(Guid meetingId);
        Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForDraftMinutesAsync(Guid forumId);

        Task<Tuple<bool,string,List<MeetingDto>>> GetMeetingsByUserAccessAsync(GetMeetingByUserAccessRequestDto request);
        Task<ApiResponse<List<MeetingDetailsDto>>> GetMeetingDetailsByForumIdAsync(Guid forumId);
    }
}
