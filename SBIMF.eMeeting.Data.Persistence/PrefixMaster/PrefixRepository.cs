using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.PrefixMaster;
using SBIMF.eMeeting.Interface.PrefixMaster;

namespace SBIMF.eMeeting.Data.Persistence.PrefixMaster
{
    public class PrefixRepository : IPrefixRepository
    {
        private readonly DbContext _dbContext;

        public PrefixRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<PrefixDTO>> GetAllPrefixesAsync()
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 250, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<PrefixDTO>(
                "stp_GetAllPrefixes",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            if (!isSuccess)
                throw new Exception(message);

            return result;
        }
    }
}
