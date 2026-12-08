using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Noting;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;
using SBIMF.eMeeting.Interface.IpadApi.Noting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.IpadApi.Noting
{
    public class NotingRepository : INotingRepository
    {
        private readonly DbContext _dbContext;
        public NotingRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Tuple<bool, string>> DeleteNoting(Guid notingRemoteId, Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@RemoteNotingId", notingRemoteId);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteNotingWCF",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

        public async Task<ApiResponse<List<NotingDetailsDTO>>> GetNotingsByMeeting(Guid userId,Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Guid);
            parameters.Add("@MeetingId", meetingId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<NotingDetailsDTO>(
               "stp_GetNotingsByMeetingWCF",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new ApiResponse<List<NotingDetailsDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = result.ToList()
            };
        }

    }
}
