using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SBIMF.eMeeting.DTO.Transaction.MasterAgenda.AgendaApprovalDto;

namespace SBIMF.eMeeting.Interface.Transaction.MasterAgenda
{
    public interface IAgendaRepository
    {
        Task<Tuple<bool, string, Guid?>> InsertAgendaAsync(AgendaCreateRequestDTO dto);
        Task<Tuple<bool, string, List<MasterAgendaDTO>?>> GetAllMasterAgendasAsync(MasterAgendaRequestDTO dto);
        Task<Tuple<bool, string, AgendaDetailsDto>?> GetAgendaDetailsByIdAsync(Guid agendaId);
        Task<Tuple<bool, string, List<ApproveAgendaDTO>?>> GetAgendaDetailsByMeetingIdAndUserId(Guid meetingId, Guid UserId);

        Task<Tuple<bool, string>> UpdateAgendaAsync(UpdateAgendaDto dto);

        Task<Tuple<bool, string>> DeleteMasterAgendaAsync(DeleteMasterAgendaRequestDto request);


        Task<Tuple<bool, string , List<AgendaTitleDto>>> GetAllAgendaTitlesByEntityAsync(AgendaRequestTitleDto dto);

        // for agenda

        Task<Tuple<bool, string, List<MeetingAgendaDto>>> GetAllMeetingAgendaByUserEntityAsync(MeetingAgendaRequestDTO dto);




        // sub agenda

        Task<Tuple<bool, string, List<SubAgendaDto>>> GetSubAgendaByParentIdAsync(Guid parentAgendaId);

        // get by id 
        Task<Tuple<bool, string, List<GetAgendaDto>>> GetAgendaByMeetingIdAsync(Guid meetingId);
        // order 
        Task<Tuple<bool, string>> UpdateAgendaOrderAsync(UpdateAgendaOrderRequest request);
        //publish 

        Task<Tuple<bool, string, List<AgendaApprovalDto>>> GetAgendaByMeetingIdToPublishAsync(Guid meetingId);

        Task<Tuple<bool, string>> PublishAgendaAsync(PublishAgendasRequestDto request);

        Task<Tuple<bool, string>> UpdateAgendaCheckerAsync(UpdateAgendaCheckerRequestDto dto);

        Task<Tuple<bool, string, List<AgendaByMeetingAndCheckerResponseDto>?>> GetAgendaByMeetingIdAndCheckerAsync(GetAgendaByMeetingIdAndCheckerRequestDto request);
    }
}
