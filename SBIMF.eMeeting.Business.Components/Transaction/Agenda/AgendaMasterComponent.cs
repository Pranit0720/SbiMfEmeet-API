using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.Interface.Transaction.Agenda;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.Agenda
{
    public class AgendaMasterComponent
    {
        private readonly IAgendaMasterRepository _agendaMasterRepository;
        private readonly CommonComponent _commonComponent;

        public AgendaMasterComponent(CommonComponent commonComponent, IAgendaMasterRepository agendaMasterRepository)
        {
            _commonComponent = commonComponent;
            _agendaMasterRepository = agendaMasterRepository;
        }

        public async Task<Tuple<bool, string, Guid?>> InsertAgendaMaster(AgendaMasterCreateRequestDTO agenda)
        {
            //var Encresult = _commonComponent.EncryptOnlyStringFields(agenda);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().InsertMasterAgenda);

            //_commonComponent.EncryptOnlyStringFields(request);

            var resultEncryption = _commonComponent.EncryptAllFieldsExcept(agenda, skipFields);


            var result = await _agendaMasterRepository.InsertAgendaAsync(resultEncryption);

            return new Tuple<bool, string, Guid?>(result.Item1, result.Item2, result.Item3);
        }
        public async Task<ApiResponse<List<ApprovedAgendaDto>>> GetApprovedAgendasByMeetingIdAsync(Guid meetingId)
        {
            var result = await _agendaMasterRepository.GetApprovedAgendasByMeetingIdAsync(meetingId);
            _commonComponent.DecryptOnlyStringFields(result.Data);
            return result;
        }


    }
}
