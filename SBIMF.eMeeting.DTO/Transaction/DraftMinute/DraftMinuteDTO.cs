using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class DraftMinuteDTO
    {
        public string EntityName { get; set; }
        public string ForumName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid DraftMinutesId { get; set; }
        public string MeetingTime { get; set; }
        public string DraftMinute { get; set; }
        public DateTime CreatedOn { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MeetingNumber { get; set; }
        public string UserName { get; set; }
        public string EncryptionKey { get; set; }
        public string DraftMOMName { get; set; }
    }
    public class DraftMinuteDetailsDto
    {
        public string EntityName { get; set; }
        public string ForumName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid DraftMinutesId { get; set; }
        public string MeetingTime { get; set; }
        public string DraftMinute { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MeetingNumber { get; set; }
        public string UserName { get; set; }
        public string EncryptionKey { get; set; }
    }
    public class InsertDraftMinuteRequest
    {
        public string DraftMinute { get; set; }
        public Guid MeetingId { get; set; }
        public Guid CreatedBy { get; set; }
        public string? EncryptionKey { get; set; }
        public string DraftMOMName { get; set; }
    }
    public class UpdateDraftMinuteRequest
    {
        public Guid DraftMinutesId { get; set; }
        public string DraftMinute { get; set; }
        public string DraftMOMName { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? EncryptionKey { get; set; }
    }

    public class DraftMinuteDeleteDto
    {
        public Guid DraftMinuteId { get; set; }
        public Guid DeletedBy { get; set; }
    }


}
