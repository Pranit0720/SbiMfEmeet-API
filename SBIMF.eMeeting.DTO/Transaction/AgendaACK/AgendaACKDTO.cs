using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.AgendaACK
{
    public class AgendaACKDTO
    {
        public long AgendaAcknowledgementId { get; set; }
        public Guid? MeetingId { get; set; }
        public DateTime? NoticeReadOn { get; set; }
        public DateTime? AgendaReadOn { get; set; }
        public Guid? UserId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool? IsNoticeRead { get; set; }
        public bool? AgendaRead { get; set; }

        // Extra fields coming from SP joins
        public DateTime? PublishDate { get; set; }
        public Guid? PublishBy { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Prefix { get; set; }

        public string? AckFirstName { get; set; }
        public string? AckLastName { get; set; }
        public string? AckSuffix { get; set; }
    }
}
