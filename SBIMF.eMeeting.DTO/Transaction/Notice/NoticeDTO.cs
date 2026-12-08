using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Notice
{
    public class NoticeCreateRequestDTO
    {
        public Guid MeetingId { get; set; }
        public string NoticeMessage { get; set; }
        public Guid? NoticeChecker { get; set; }
        public Guid CreatedBy { get; set; }
        public bool SendToChecker { get; set; }   
    }

    public class NoticeDTOGetByID
    {
        public Guid NoticeId { get; set; }
        public Guid MeetingId { get; set; }
        public string? NoticeMessage { get; set; }
        public Guid? NoticeChecker { get; set; }
        public string? IsApproved { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
    public class NoticeUpdateRequestDTO
    {
        public Guid NoticeId { get; set; }
        public Guid MeetingId { get; set; }
        public string NoticeMessage { get; set; } 
        public Guid NoticeChecker { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool? SendToChecker { get; set; }
    }



    // Notice get by meeting id 

    public class GetNoticeByMeetingIdRequestDto
    {
        public Guid MeetingId { get; set; }
    }

    public class NoticeResponseDto
    {
        public Guid NoticeId { get; set; }
        public Guid MeetingId { get; set; }
        public string NoticeMessage { get; set; }
        public Guid? NoticeChecker { get; set; }
        public string IsApproved { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
    }

   


}
