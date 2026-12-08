using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Scheduler
{
    public interface ISchedulerRepository
    {
        Task<ApiResponse<object>> CreateOrUpdateSchedulerAsync(SchedulerDTO request);
        Task<ApiResponse<SchedulerInfoDto>> GetSchedulerInfoByEntityIdAsync(Guid entityId);
    }
}
