using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Transaction.AgendaACK;

namespace SBIMF.eMeeting.Interface.Transaction.AgendaACK
{
    public interface IAgendaACKRepository
    {
        Task<Tuple<bool, string, List<AgendaACKDTO>?>> GetAllAcknowledgement(Guid meetingId);
    }
}
