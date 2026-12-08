using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.UploadMinute
{
    public interface IUploadMinuteRepository
    {
        Task<ApiResponse<List<UploadMinuteDTO>>> GetAllUploadMinutesAsync();
        Task<ApiResponse<UploadMinuteAccessDto>> GetUploadMinutesById(Guid uploadMinutesId);
        Task<ApiResponse<UploadMinuteDto>> GetMinutesByMeetingId(Guid meetingId);
        Task<ApiResponse<object>> InsertUploadMinuteAsync(UploadMinuteInsertDto dto);
        Task<ApiResponse<object>> UpdateUploadMinuteAsync(UploadMinuteUpdateDto dto);
        Task<ApiResponse<object>> DeleteUploadMinuteAsync(UploadMinuteDeleteDto dto);
        Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForUploadMinutesAsync(Guid forumId);
        Task<ApiResponse<List<UploadMinuteAccessDto>>> GetUploadMinutesByUserAccessAsync(Guid userId, Guid entityId);
    }
}
