using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.AgendaAccess;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;


namespace SBIMF.eMeeting.Business.Components.Transaction.AgendaAccess
{
    public class AgendaAccessComponent
    {
        private readonly IAgendaAccessRepository _agendaAccessRepository;

        private readonly CommonComponent _commoncomponent;
        public AgendaAccessComponent(IAgendaAccessRepository agendaAccessRepository, CommonComponent commoncomponent)
        {
            _agendaAccessRepository = agendaAccessRepository;
            _commoncomponent = commoncomponent;
        }
        public async Task<ApiResponse<List<AgendaAccessDTO>>> GetAgendaAccesByUserIdAndMeetingIdAsync(Guid userId, Guid meetingId)
        {
            var result = await _agendaAccessRepository.GetAgendaAccessByUserAccessAsync(userId, meetingId);

            return result;
        }
        public async Task<ApiResponse<object>> InsertAgendaAccessAsync(InsertAgendaAccessRequest request)
        {
            var result = await _agendaAccessRepository.InsertAgendaAccessAsync(request);

            return result;
        }
        public async Task<ApiResponse<object>> UpdateUserAgendaAsync(UpdateUserAgendaRequest request)
        {
            return await _agendaAccessRepository.UpdateUserAgendaAsync(request);
        }

    }
}
