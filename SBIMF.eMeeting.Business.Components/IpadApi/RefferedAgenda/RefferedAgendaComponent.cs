using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda; 
using SBIMF.eMeeting.Interface.IpadApi.RefferedAgenda;

namespace SBIMF.eMeeting.Business.Components.IpadApi.RefferedAgenda
{
    public class RefferedAgendaComponent
    {
        private readonly CommonComponent _commoncomponent;
        private readonly IRefferedAgendaRepository _refferedAgendaRepository;
        public RefferedAgendaComponent(CommonComponent commonComponent, IRefferedAgendaRepository refferedAgendaRepository)
        {
            _commoncomponent = commonComponent;
            _refferedAgendaRepository = refferedAgendaRepository;
        }
        public async Task<Tuple<bool, string, List<RefferedAgendaDTO>?>> GetRefferedAgendaByUserId(Guid userId)
        {
            // Call repository (this executes your SP and gets IsSuccess + Message)
            var response = await _refferedAgendaRepository.GetRefferedAgndaByUserId(userId);

            // If stored procedure failed
            if (!response.IsSuccess)
                return new Tuple<bool, string, List<RefferedAgendaDTO>?>(false, response.Message, null);

            // Even if data is empty, it's still success — just return the SP message
            return new Tuple<bool, string, List<RefferedAgendaDTO>?>(true, response.Message, response.Data);
        }

    }
}
