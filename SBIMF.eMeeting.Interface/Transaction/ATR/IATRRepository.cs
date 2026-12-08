using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface
{
    public interface IATRRepository
    {
        Task<ApiResponse<List<AtrDTO>>> GetAllATRByMeetingIdAsync(Guid meetingId);
        Task<ApiResponse<List<AtrReportResponseDto>>> GetAtrReportAsync(AtrReportRequestDto request);
        Task<ApiResponse<ATRDetailDTO>> GetATRByIdAsync(Guid atrID);
        Task<ApiResponse<Guid>> InsertATRDetailsAsync(ATRInsertRequestDto request);
        Task<ApiResponse<object>> UpdateATRDetailsAsync(ATRUpdateRequestDto request);
        Task<ApiResponse<object>> DeleteATRDetailsByIdAsync(ATRDeleteRequestDto request);
        Task<ApiResponse<List<ATRDto>>> GetATRByUserAndForumIdAsync(GetATRRequest request);
        Task<ApiResponse<object>> UpdateATRDetailsAsync(UpdateATRRequest request);
        Task<ApiResponse<List<ATRUserEmailDto>>> GetATRUserEmailsByEntityAsync(Guid entityId);
    }
}
