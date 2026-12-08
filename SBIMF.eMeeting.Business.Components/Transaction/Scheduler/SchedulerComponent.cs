using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Scheduler;
using SBIMF.eMeeting.Interface.Transaction.Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.Scheduler
{
    public class SchedulerComponent
    {
        private readonly ISchedulerRepository _schedulerRepository;

        public SchedulerComponent(ISchedulerRepository schedulerRepository)
        {
            _schedulerRepository = schedulerRepository;
        }

        public async Task<ApiResponse<object>> CreateOrUpdateSchedulerAsync(SchedulerDTO request)
        {
            return await _schedulerRepository.CreateOrUpdateSchedulerAsync(request);
        }
        public async Task<ApiResponse<SchedulerInfoDto>> GetSchedulerInfoByEntityIdAsync(Guid entityId)
        {
            return await _schedulerRepository.GetSchedulerInfoByEntityIdAsync(entityId);
        }
    }
}
