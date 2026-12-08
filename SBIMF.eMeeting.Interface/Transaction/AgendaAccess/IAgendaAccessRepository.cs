using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.AgendaAccess
{
    public interface IAgendaAccessRepository
    {
        Task<ApiResponse<List<AgendaAccessDTO>>> GetAgendaAccessByUserAccessAsync(Guid userId, Guid meetingId);
        Task<ApiResponse<object>> InsertAgendaAccessAsync(InsertAgendaAccessRequest dto);
        Task<ApiResponse<object>> UpdateUserAgendaAsync(UpdateUserAgendaRequest request);


    }
}
