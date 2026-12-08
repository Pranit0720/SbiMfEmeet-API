using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.Interface.Transaction.MarkAttendence
{
    public interface IMarkAttendenceRepository
    {
        Task<(bool IsSuccess, string Message, List<MarkAttendenceDTO> Users)>GetUsersByMeetingIdAsync(Guid meetingId);

        Task<(bool IsSuccess, string Message)>InsertOrUpdateAttendanceAsync(InsertOrUpdateAttendanceDto dto);
        Task<(bool IsSuccess, string Message, List<AttendanceDataDTO> Users)> GetAttendanceDataByMeetingAsync(Guid meetingId);

    }
}
