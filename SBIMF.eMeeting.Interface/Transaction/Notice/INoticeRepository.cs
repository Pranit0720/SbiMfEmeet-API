using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.DTO.Transaction.Notice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Notice
{

    public interface INoticeRepository
    {
        Task<Tuple<bool, string>> AddNoticeAsync(NoticeCreateRequestDTO dto);
        Task<Tuple<bool, string, NoticeDTOGetByID?>> GetNoticeByIdAsync(Guid noticeId);
        Task<Tuple<bool, string, NoticeResponseDto?>> GetNoticeByMeetingIdAsync(Guid meetingId);
        Task<Tuple<bool, string>> UpdateNoticeAsync(NoticeUpdateRequestDTO dto);
    }
}
