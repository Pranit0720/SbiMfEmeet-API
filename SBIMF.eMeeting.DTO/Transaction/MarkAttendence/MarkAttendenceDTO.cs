using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.MarkAttendence
{
    public class MarkAttendenceDTO
    {
        public Guid UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Prefix { get; set; }
        public bool IsMaker { get; set; } 
    }

    public class InsertOrUpdateAttendanceDto
    {
        public Guid MeetingId { get; set; }
        public Guid UserId { get; set; }
        public bool Attendance { get; set; }
        public Guid CreatedBy { get; set; }
    }

    public class AttendanceDataDTO
    {
        public Guid AttendanceId { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingTime { get; set; } 
        public string MeetingNumber { get; set; } 

        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }

        public string Attending { get; set; }
        public string Reason { get; set; }
    }


}
