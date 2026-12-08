using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class UploadMinuteDTO
    {
        public Guid UploadMinuteId { get; set; }
        public string UploadFile { get; set; }
        public Guid MeetingId { get; set; }
        public string IsApproved { get; set; }
        public Guid ApprovedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid UplaodMinuteChecker { get; set; }
        public string EncryptionKey { get; set; }
    }

    public class UploadMinuteInsertDto
    {
        public string UploadFile { get; set; }
        public Guid MeetingId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UplaodMinuteChecker { get; set; }
        public bool SendToChecker { get; set; }
        public bool NotifyChecker { get; set; }
        public string? EncryptionKey { get; set; }
    }

    public class UploadMinuteUpdateDto
    {
        public Guid UploadMinuteId { get; set; }
        public string UploadFile { get; set; }
        // public Guid MeetingId { get; set; } // commented out per SP
        public Guid UpdatedBy { get; set; }
        public Guid UplaodMinuteChecker { get; set; }
        public bool SendToChecker { get; set; }
        public bool NotifyChecker { get; set; }
        public string? EncryptionKey { get; set; }
    }
    public class UploadMinuteDeleteDto
    {
        public Guid UploadMinuteId { get; set; }
        public Guid DeletedBy { get; set; }
    }
    public class UploadMinuteDetailsDTO
    {
        public Guid UploadMinuteId { get; set; }
        public string UploadFile { get; set; }
        public Guid MeetingId { get; set; }
        public string IsApproved { get; set; }
        public Guid ApprovedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid UplaodMinuteChecker { get; set; }
        public string EncryptionKey { get; set; }
    }
    public class MeetingUploadDto
    {
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid ForumId { get; set; }
        public string MeetingTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string ForumName { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public string MeetingNumber { get; set; }
        public Guid MeetingChecker { get; set; }
    }

    public class UploadMinuteAccessDto
    {
        public string EntityName { get; set; }
        public string ForumName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public Guid UploadMinuteId { get; set; }
        public string MeetingTime { get; set; }
        public string UploadFile { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MeetingNumber { get; set; }
        public string UserName { get; set; }
        public string EncryptionKey { get; set; }
    }
    public class UploadMinuteDto
    {
        public Guid UploadMinuteId { get; set; }
        public string UploadFile { get; set; }
        public Guid MeetingId { get; set; }
        public string IsApproved { get; set; }
        public Guid ApprovedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid UploadMinuteChecker { get; set; }
        public string EncryptionKey { get; set; }
    }


}
