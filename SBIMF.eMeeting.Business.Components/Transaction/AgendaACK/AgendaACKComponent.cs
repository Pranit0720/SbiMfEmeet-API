using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AgendaACK;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.AgendaACK;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;

namespace SBIMF.eMeeting.Business.Components.Transaction.AgendaACK
{
    public class AgendaACKComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly IAgendaACKRepository _agendaACKRepository;
        public AgendaACKComponent(CommonComponent commonComponent,IAgendaACKRepository agendaACKRepository)
        {
            _commonComponent = commonComponent;
            _agendaACKRepository = agendaACKRepository;
        }
        public async Task<Tuple<bool, string, List<AgendaACKDTO>?>> GetAllAcknowledgement(Guid meetingId)
        { 
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllAcknowledgement); 
            var result = await _agendaACKRepository.GetAllAcknowledgement(meetingId); 
            if (result.Item3 != null && result.Item3.Count > 0)
            {
                _commonComponent.DecryptOnlyStringFields(result.Item3);
            } 
            return Tuple.Create(result.Item1, result.Item2, result.Item3);
        } 
    }
}
