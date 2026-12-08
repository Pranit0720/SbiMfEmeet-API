using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;

namespace SBIMF.eMeeting.Interface.IpadApi.RefferedAgenda
{
    public interface IRefferedAgendaRepository
    {
        Task<ApiResponse<List<RefferedAgendaDTO>>> GetRefferedAgndaByUserId(Guid userId);
    }
}
