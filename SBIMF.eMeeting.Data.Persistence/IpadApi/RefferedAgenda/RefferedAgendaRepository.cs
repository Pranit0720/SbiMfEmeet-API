using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Interface.IpadApi.RefferedAgenda;

namespace SBIMF.eMeeting.Data.Persistence.IpadApi.RefferedAgenda
{
    public class RefferedAgendaRepository : IRefferedAgendaRepository
    {
        private readonly DbContext _dbContext;
        public RefferedAgendaRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResponse<List<RefferedAgendaDTO>>> GetRefferedAgndaByUserId(Guid userId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<RefferedAgendaDTO>(
               "stp_GetRefferedByUserWCF",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new ApiResponse<List<RefferedAgendaDTO>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = result.ToList()
            };
        }
    }
}
