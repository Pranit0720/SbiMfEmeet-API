using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.ForumAccessRight;
using SBIMF.eMeeting.Interface.Master.ForumAccessRight;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence
{
    public class ForumAccessRightRepository: IForumAccessRightRepository
    {
        private readonly DbContext _dbContext;

        public ForumAccessRightRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string,List<UserForumDto>?>> GetUserForumByEntityAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<UserForumDto>(
                "dbo.stp_GetUserForumByEntity",
                param: parameters,
                commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UserForumDto>?>(isSuccess, message, result?.ToList());
        }
        public async Task<ApiResponse<object>> InsertUserForumsAsync(InsertUserForumDto request)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@UserIds", request.UserIds);
            parameters.Add("@AccessRights", request.AccessRights);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertUserForums", parameters, commandType: CommandType.StoredProcedure);

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public async Task<ApiResponse<List<ForumAccessDto>>> GetForumAccessByUserAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var data = (await conn.QueryAsync<ForumAccessDto>(
                "stp_GetForumAccessByUser",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new ApiResponse<List<ForumAccessDto>>
            {
                IsSuccess=isSuccess,
                Message=message,
                Data= data
            };
        }

        public async Task<ApiResponse<object>> UpdateForumAccessAsync(UpdateForumAccessRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();



            var parameters = new DynamicParameters();
            parameters.Add("@UserIds", request.UserIds);
            parameters.Add("@AccessRights", request.AccessRights);
            parameters.Add("@InsertUserIds", request.InsertUserIds);
            parameters.Add("@InsertAcceessRights", request.InsertAcceessRights);
            parameters.Add("@DeleteUserIds", request.DeleteUserIds);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@UpdatedBy", request.CreatedBy);
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateForums", parameters, commandType: CommandType.StoredProcedure);


            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }


        public async Task<ApiResponse<object>> DeleteUserForumByIdAsync(DeleteUserForumRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            // Define parameters and pass them to the stored procedure
            var parameters = new DynamicParameters();
            parameters.Add("@UserID", request.UserId);
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@DeletedBy", request.DeletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // Execute the stored procedure
            await conn.ExecuteAsync("dbo.stp_DeleteUserForumById", parameters, commandType: CommandType.StoredProcedure);

            // Return a response using the output parameters
            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }

    }
}
