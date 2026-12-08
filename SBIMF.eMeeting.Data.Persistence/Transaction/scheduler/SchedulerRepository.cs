using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Scheduler;
using SBIMF.eMeeting.Interface.Transaction.Scheduler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.scheduler
{
    public class SchedulerRepository: ISchedulerRepository
    {
        private readonly DbContext _dbContext;

        public SchedulerRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResponse<object>> CreateOrUpdateSchedulerAsync(SchedulerDTO request)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@Frequency", request.Frequency);
            parameters.Add("@Enable", request.Enable);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_CreateUpdateSchedulerInfo]",
                parameters,
                commandType: CommandType.StoredProcedure
            );



            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),

            };
        }

        public async Task<ApiResponse<SchedulerInfoDto>> GetSchedulerInfoByEntityIdAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<SchedulerInfoDto>(
                "[dbo].[sp_GetSchedulerInfoByEntityId]",
                parameters,
                commandType: CommandType.StoredProcedure
            )).FirstOrDefault();

            return new ApiResponse<SchedulerInfoDto>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result
            };
        }
    }
}
