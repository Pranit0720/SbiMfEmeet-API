using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Agenda
{
    public interface IAgendaMasterRepository
    {
        Task<Tuple<bool, string, Guid?>> InsertAgendaAsync(AgendaMasterCreateRequestDTO dto);
        //Task<Tuple<bool, string, List<MasterAgendaDTO>?>> GetAllMasterAgendasAsync(MasterAgendaRequestDTO dto);
        //Task<Tuple<bool, string, AgendaDetailsDto>?> GetAgendaDetailsByIdAsync(Guid agendaId);

        //Task<Tuple<bool, string>> UpdateAgendaAsync(UpdateAgendaDto dto);

        //Task<Tuple<bool, string>> DeleteMasterAgendaAsync(DeleteMasterAgendaRequestDto request);
        Task<ApiResponse<List<ApprovedAgendaDto>>> GetApprovedAgendasByMeetingIdAsync(Guid meetingId);

    }
}
