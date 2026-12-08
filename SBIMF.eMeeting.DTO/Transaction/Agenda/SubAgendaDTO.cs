using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Agenda
{
    /*internal class SubAgendaDTO
    {
    }*/

    public class SubAgendaDto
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
        public bool IsActive { get; set; }
        public string DeletedAgenda { get; set; }
        public string AgendaSerial { get; set; }
    }

}
