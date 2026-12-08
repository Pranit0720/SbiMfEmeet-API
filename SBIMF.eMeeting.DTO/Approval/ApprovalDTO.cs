using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Approval
{
    //internal class ApprovalDTO
    //{
    //}

    public class UnapprovedForumDto
    {
        public Guid CreatedBy { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public Guid EntityChecker { get; set; }
        public string ForumName { get; set; }
        public string ForumShortName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public string IsApproved { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool isEnable { get; set; }
        public DateTime CreatedOn { get; set; }

    }
    public class UnapprovedMeetingResponseDto
    {
        public Guid CreatedBy { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public Guid EntityChecker { get; set; }
        public string ForumName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingNumber { get; set; }
        public string MeetingTime { get; set; }
        public string IsApproved { get; set; }
        public Guid UpdatedBy { get; set; }
    }


    public class UnapprovedUserDto
    {
        public Guid UpdatedBy { get; set; }
        public Guid UserId { get; set; }
        public string IsApproved { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Photograph { get; set; }
        public string Designation { get; set; }
        public string UserName { get; set; }
        public string CreaterFirstName { get; set; }
        public string CreaterLastName { get; set; }
        public string MeetingVenue { get; set; }

        // Newly included fields from your SP
        public string PANNo { get; set; }
        public string ResidentialAddress { get; set; }
        public string ResidencePhone { get; set; }
        public string Moblie { get; set; }  // note: same spelling as DB
        public string DINNumber { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhone { get; set; }
        public string EmailID1 { get; set; }
        public string EmailID2 { get; set; }
        public string SecretaryName { get; set; }
        public string SecretaryResidentalPhone { get; set; }
        public string SecretaryOfficePhone { get; set; }
        public string SecretaryMobile { get; set; }
        public string SecretaryEmailID1 { get; set; }
        public string SecretaryEmailID2 { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWeb { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid? CreatedBy { get; set; }

        // Added from join
        public string EntityName { get; set; }

    }

    public class GetCheckerId
    {
        public Guid CheckerId { get; set; }
    }
    public class GetuserId
    {
        public Guid UserId { get; set; }
    }



    public class UnapprovedNoticeDto
    {
        public Guid UpdatedBy { get; set; }
        public Guid NoticeId { get; set; }
        public Guid MeetingId { get; set; }
        public string NoticeMessage { get; set; }
        public Guid NoticeChecker { get; set; }
        public string IsApproved { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingNumber { get; set; }
        public string MeetingTime { get; set; }
        public Guid EntityId { get; set; }
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid UserId { get; set; }
    }


    public class UnapprovedAgendaMeetingDto
    {
        public Guid Agenda_UpdatedBy { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingTime { get; set; }
        public Guid ForumId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public string ForumName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid MeetingChecker { get; set; }
        public string IsApproved { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public Guid UserId { get; set; }
    }



    public class UnapprovedMinuteDto
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string? MeetingVenue { get; set; }
        public string? MeetingTime { get; set; }
        public Guid EntityId { get; set; }
        public Guid ForumId { get; set; }
        public string? ForumName { get; set; }
        public Guid UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public Guid UploadMinuteId { get; set; }
        public string? UploadFile { get; set; }
        public string? EncryptionKey { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? MeetingNumber { get; set; }
        public string? IsApproved { get; set; }
    }


    public class ApproveRejectRequest
    {
        public Guid UserId { get; set; }           // User performing the action
        public string Transaction { get; set; }    // Entity type: Entity, Forum, Meeting, User, etc.
        public string Action { get; set; }         // "Approved" or "Rejected"
        public Guid Id { get; set; }               // ID of the target record
        public bool Enable { get; set; }           // Enable flag (if applicable)
        public string? DeclineReason { get; set; } // Optional rejection reason
    }



    public class GetAgendaByMeetingIdAndCheckerRequestDto
    {
        public Guid MeetingId { get; set; }
        public Guid CheckerId { get; set; }
    }

    public class AgendaByMeetingAndCheckerResponseDto
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
        public bool IsPublished { get; set; }
        public Guid? PublishedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid MeetingId { get; set; }
        public int AgendaOrder { get; set; }
        public string ForumName { get; set; }
        public string EntityName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingTime { get; set; }
        public string DeletedAgenda { get; set; }
        public string Classification { get; set; }
    } 



}
