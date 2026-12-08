using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Approval
{

    public class GetPendingDetailsRequestDto
    {
        public Guid EntityId { get; set; }
        public Guid UserId { get; set; }
    }

    public class PendingUserDto
    {
        public Guid UserId { get; set; }
        public string? IsApproved { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Photograph { get; set; }
        public string? Designation { get; set; }
        public string? UserName { get; set; }
        public string? CreaterFirstName { get; set; }
        public string? CreaterLastName { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
        public string? DeclineReason { get; set; }
    }

    public class PendingForumDto
    {
        public Guid ForumId { get; set; }
        public string? ForumName { get; set; }
        public string? EntityName { get; set; }
        public string? IsApproved { get; set; }
        public string? DeclineReason { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
    }

    public class PendingMeetingDto
    {
        public Guid MeetingId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? MeetingNumber { get; set; }
        public string MeetingDate { get; set; }
        public string? MeetingTime { get; set; }
        public string? MeetingVenue { get; set; }
        public string? ForumName { get; set; }
        public string? EntityName { get; set; }
        public string? IsApproved { get; set; }
        public string? DeclineReason { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
    }

    public class PendingNoticeDto
    {
        public Guid NoticeId { get; set; }
        public Guid MeetingId { get; set; }
        public string? NoticeMessage { get; set; }
        public string? ForumName { get; set; }
        public string? IsApproved { get; set; }
        public string? DeclineReason { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class PendingAgendaDto
    {
        public Guid MeetingId { get; set; }
        public string? EntityName { get; set; }
        public string? ForumName { get; set; }
        public string? IsApproved { get; set; }
        public string? DeclineReason { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
    }

    public class PendingMinuteDto
    {
        public Guid UploadMinuteId { get; set; }
        public Guid MeetingId { get; set; }
        public string? UploadFile { get; set; }
        public string? ForumName { get; set; }
        public string? IsApproved { get; set; }
        public string? DeclineReason { get; set; }
        public string? CheckerFirstName { get; set; }
        public string? CheckerLastName { get; set; }
    }

    public class PendingDetailsResponseDto
    {
        public List<PendingUserDto>? Users { get; set; }
        public List<PendingForumDto>? Forums { get; set; }
        public List<PendingMeetingDto>? Meetings { get; set; }
        public List<PendingNoticeDto>? Notices { get; set; }
        public List<PendingAgendaDto>? Agendas { get; set; }
        public List<PendingMinuteDto>? Minutes { get; set; }
    }

}
