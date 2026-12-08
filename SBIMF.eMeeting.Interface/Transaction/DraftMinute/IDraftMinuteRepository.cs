using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.DraftMinute
{
    public interface IDraftMinuteRepository
    {
        Task<ApiResponse<List<DraftMinuteDTO>>> GetDraftMinuteByUserAccessAsync(Guid userId, Guid entityId);
        Task<ApiResponse<DraftMinuteDetailsDto>> GetDraftMinutesById(Guid draftMinutesId);
        Task<ApiResponse<object>> InsertDraftMinuteAsync(InsertDraftMinuteRequest request);
        Task<ApiResponse<object>> UpdateDraftMinuteAsync(UpdateDraftMinuteRequest request);
        Task<ApiResponse<object>> DeleteDraftMinuteAsync(DraftMinuteDeleteDto dto);
    }
}
