using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.AgendaAccess
{
    public class AgendaAccessDTO
    {
        public Guid UserAgendaId { get; set; }
        public Guid UserId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid AgendaId { get; set; }
        public bool IsShow { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdateBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public bool IsActive{ get; set; }
    }
    public class GetAgendaRequest
    {
        public Guid UserId { get; set; }
        public Guid MeetingId { get; set; }
    }
    public class InsertAgendaAccessRequest
    {
        public Guid UserId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid CreatedBy { get; set; }
        public string AgendaIds { get; set; }
    }
    public class UpdateUserAgendaRequest
    {
        public Guid UserId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid UpdatedBy { get; set; }
        public string InsertAgendaIds { get; set; }
        public string DeleteAgendaIds { get; set; }
    }
}
