using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Meeting
{
    /*  //internal class MettingDTO
      //{
      //}*/

    public class MeetingDTO
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string? MeetingVenue { get; set; }
        public Guid ForumId { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public string? Status { get; set; }
        public string? MeetingTime { get; set; }
        public Guid? MeetingChecker { get; set; }
        public string? IsApproved { get; set; }
        public string? ApproveBy { get; set; }
        public bool IsEnable { get; set; }
        public string? DeclineReason { get; set; }
        public string? MeetingNumber { get; set; }
        public string? Convenor { get; set; }
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }

    }




    public class MeetingCreateRequestDTO
    {
        public string? MeetingDate { get; set; }
        public string? MeetingVenue { get; set; }
        public string? MeetingTime { get; set; } 
        public Guid? ForumId { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? MeetingChecker { get; set; }
        public bool? SendToChecker { get; set; } 
        public string? MeetingNumber { get; set; }
        public string? Convenor { get; set; } 

        public bool NotifyChecker { get; set; }
    }


    public class MeetingSimpleDTOGetByID
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string? MeetingVenue { get; set; }
        public Guid ForumId { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? MeetingTime { get; set; }
        public string? MeetingNumber { get; set; }
        public Guid? MeetingChecker { get; set; }
        public string? Convenor { get; set; }
    }

 

    public class MeetingUpdateRequestDTO
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingTime { get; set; }
        public string? MeetingVenue { get; set; }
        public Guid ForumId { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid? MeetingChecker { get; set; }
        public bool? SendToChecker { get; set; } 
        public string? MeetingNumber    { get; set; }
        public string? Convenor { get; set; }
    }





    // Meeting user access

    public class GetMeetingByUserAccessRequestDto
    {
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
    }

    public class MeetingDto
    {
        public Guid ForumId { get; set; }
        public string EntityName { get; set; }
        public string ForumName { get; set; }
        public Guid EntityId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingTime { get; set; }
        public Guid MeetingId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string MeetingNumber { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public Guid MeetingChecker { get; set; }

        public string NoticeApprovalStatus { get; set; }

    }
    public class MeetingDetailsDto
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid ForumId { get; set; }
        public string MeetingTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string ForumName { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public string MeetingNumber { get; set; }
        public Guid MeetingChecker { get; set; } = Guid.NewGuid();
        public bool IsActive { get; set; }
    }


}
