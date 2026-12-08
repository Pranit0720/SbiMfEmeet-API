using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.BOD;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.BOD
{
    public class BODRepository : IBODRepository
    {
        private readonly DbContext _dbContext;

        public BODRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string>> AddKeyInfoAsync(BODCreateRequestDTO request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Designation", request.Designation);
            parameters.Add("@Description", request.Description);
            parameters.Add("@Photograph", request.Photograph);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@Name", request.Name);
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@PrefixId", request.PrefixId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertKeyInfo", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> DeleteKeyInfoAsync(Guid keyInformationId, Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@KeyInformationId", keyInformationId);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteKeyInfoById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }


        public async Task<IEnumerable<BODDTO>> GetAllKeyInfoAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<BODDTO>(
                "stp_GetAllKeyInfo",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            if (!isSuccess)
                throw new Exception(message);

            return result;
        }

        public async Task<(bool IsSuccess, string Message, BODDTO Data)> GetKeyInfoByIdAsync(Guid keyInformationId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@KeyInformationId", keyInformationId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<BODDTO>(
                "stp_GetKeyInfoById", parameters, commandType: CommandType.StoredProcedure);

            // Get output parameters
            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }


        public async Task<Tuple<bool, string>> UpdateKeyInfoAsync(BODUpdateRequestDTO request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@KeyInformationId", request.KeyInformationId);
            parameters.Add("@Designation", request.Designation);
            parameters.Add("@Description", request.Description);
            parameters.Add("@Photograph", request.Photograph);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@Name", request.Name);
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@PrefixId", request.PrefixId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateKeyInfoById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

    }
}
