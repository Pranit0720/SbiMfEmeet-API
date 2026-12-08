using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Noting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.IpadApi.Noting
{
    public interface INotingRepository
    {
        Task<Tuple<bool, string>> DeleteNoting(Guid notingRemoteId, Guid deletedBy);
        Task<ApiResponse<List<NotingDetailsDTO>>> GetNotingsByMeeting(Guid userId, Guid meetingId);
    }
}
