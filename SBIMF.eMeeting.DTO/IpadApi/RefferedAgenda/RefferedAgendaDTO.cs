using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda
{
    public class RefferedAgendaDTO
    {
        public Guid AgendaId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public bool IsSync { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
