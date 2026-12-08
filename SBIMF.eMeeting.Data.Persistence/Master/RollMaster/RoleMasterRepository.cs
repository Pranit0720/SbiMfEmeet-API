using Dapper;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence
{
    public class RoleMasterRepository : IRoleMasterRepository
    {
        private readonly DbContext _dbContext;

        public RoleMasterRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<(List<RollDetailsDto>? Rolls, bool IsSuccess, string Message)> GetAllRollsAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", entityId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var rolls = (await conn.QueryAsync<RollDetailsDto>(
                "stp_GetAllRolls",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return (rolls, isSuccess, message);
        }

        public async Task<(List<RollDetailsDto>? Rolls, bool IsSuccess, string Message)> GetAllRole()
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var rolls = (await conn.QueryAsync<RollDetailsDto>(
                "stp_GetAllRole",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return (rolls, isSuccess, message);
        }

        public async Task<Tuple<bool, string, RoleDto?>> GetRolesByUserIdAsync(Guid userId)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                var roleDetails = (await connection.QueryAsync<RoleDto>(
                    "[dbo].[stp_GetRollByUserId]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).FirstOrDefault();

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return Tuple.Create(isSuccess, message, roleDetails);
            }
        }
        public async Task<(GetRollByIdDTO? Roll, bool IsSuccess, string Message)> GetRollByIdAsync(Guid rollMasterId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@RollMasterId", rollMasterId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<GetRollByIdDTO>(
                "stp_GetRollById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (result, isSuccess, message);
        }

        public async Task<ApiResponse<GetRollByUserIdAndEntityIdDTO>> GetRollsByUserIdAndEntityIdAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Guid);
            parameters.Add("@EntityId", entityId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var roll = await conn.QueryFirstOrDefaultAsync<GetRollByUserIdAndEntityIdDTO>(
        "stp_GetRollByUserIdandEntityId",
        parameters,
        commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new ApiResponse<GetRollByUserIdAndEntityIdDTO>
            {
                IsSuccess = isSuccess,
                Message = message,
                 Data= roll
            };
        }
        public async Task<Tuple<bool,string>> InsertRollAsync(InsertRollDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters(dto);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            await conn.ExecuteAsync("stp_InsertRoll", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> UpdateRollAsync(UpdateRollDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters(dto);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            await conn.ExecuteAsync("stp_UpdateRoll", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> DeleteRollByIdAsync(DeleteRollRequestDto dto)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@RollMasterId", dto.RollMasterId, DbType.Guid);
            parameters.Add("@DeletedBy", dto.DeletedBy, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteRollById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> DeleteSelectedRollsAsync(DeleteSelectedRollsRequestDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@RollIds", dto.RollIds, DbType.String);
            parameters.Add("@DeletedBy", dto.DeletedBy, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteSelectedRolls", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            return new Tuple<bool, string>(isSuccess, message);
        }

    }
}
