using Dapper;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.Infra.Helper;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Master.ForumMaster
{
    public class ForumRepository : IForumRepository
    {
        private readonly DbContext _dbContext;

        public ForumRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string>> AddForumAsync(ForumCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumName", dto.ForumName);
            parameters.Add("@EntityID", dto.EntityID);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@ForumShortName", dto.ForumShortName);
            parameters.Add("@ForumChecker", dto.ForumChecker);
            parameters.Add("@IsEnable", dto.IsEnable);
            parameters.Add("@MembersInfo", dto.MembersInfo);
            parameters.Add("@SendToChecker",dto.SendToChecker);

            // Output params
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertForumDetails", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message, List<ForumAccessResponseDto>? Data)> GetForumAccessByIdAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@EntityId", entityId);

            // Output params from stored procedure
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<ForumAccessResponseDto>(
       "stp_GetForumByUserAccess",
       parameters,
       commandType: CommandType.StoredProcedure
   )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }




        public async Task<(bool IsSuccess, string Message, ForumDetailsResponseDto? Data)> GetForumByIdAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<ForumDetailsResponseDto>(
                "stp_GetForumDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateForumByIdAsync(ForumUpdateRequestDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@ForumName", dto.ForumName);
            parameters.Add("@EntityID", dto.EntityID);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@ForumShortName", dto.ForumShortName);
            parameters.Add("@ForumChecker", dto.ForumChecker);
            parameters.Add("@IsEnable", dto.IsEnable);
            parameters.Add("@MembersInfo", dto.MembersInfo);
            parameters.Add("@SendToChecker", dto.SendToChecker);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateForumDetailsById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }


        public async Task<(bool IsSuccess, string Message)> DeleteForumByIdAsync(DeleteForumDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@DeletedBy", dto.DeletedBY);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteForumById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<ForumDetailsDTO>?>> GetForumDetailsByEntityIdAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId, DbType.Guid, ParameterDirection.Input);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<ForumDetailsDTO>(
                "stp_GetForumDetailsByEntityId",
                parameters,
                commandType: CommandType.StoredProcedure);

            // Get output parameter values
            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<ForumDetailsDTO>?>(isSuccess, message, result.AsList());
        }

        public async Task<Tuple<bool, string>> DeleteSelectedForumByIdAsync(string forumIds, Guid deletedBy)
        {
           
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();


            parameters.Add("@ForumIds", forumIds, DbType.String, ParameterDirection.Input);
            parameters.Add("@DeletedBy", deletedBy, DbType.Guid, ParameterDirection.Input);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteSelectedForumById",
                parameters,
                commandType: CommandType.StoredProcedure);

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


    }

}
