using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;
using SBIMF.eMeeting.Interface.IpadApi.SharedNoting;

namespace SBIMF.eMeeting.Data.Persistence.IpadApi.SharedNoting
{
    public class SharedNotingRepository : ISharedNotingRepository
    {
        private readonly DbContext _dbContext;
        public SharedNotingRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResponse<List<SharedNotingDTO>>> GetSharedNotingByUserId(Guid userId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<SharedNotingDTO>(
               "stp_GetSharedNotingWCF",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new ApiResponse<List<SharedNotingDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = result.ToList()
            };
        }
    }
}
