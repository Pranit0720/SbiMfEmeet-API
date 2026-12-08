using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;

namespace SBIMF.eMeeting.Interface.IpadApi.SharedNoting
{
    public interface ISharedNotingRepository
    {
        Task<ApiResponse<List<SharedNotingDTO>>> GetSharedNotingByUserId(Guid userId);
    }
}
