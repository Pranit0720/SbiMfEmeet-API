using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.DTO.Master.UserMaster;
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
    public class AccessRightRepository : IAccessRightRepository
    {

        private readonly DbContext _dbContext;

        public AccessRightRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<(bool IsSuccess, string Message, List<AccessRightUserDTO> Users)> GetUsersByAccessRightByEntityIdAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", entityId);

            // Output params from stored procedure
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);


            var result = (await conn.QueryAsync<AccessRightUserDTO>(
            "stp_GetForumByUserAccess",
            parameters,
            commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }


        public async Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetUsersByEntityIdNewAsync(Guid entityId)
        {


            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", entityId);

            // Output params from stored procedure
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);


            var result = (await conn.QueryAsync<UserAccessDto>(
            "[dbo].[stp_UserByAccessRightByEntityNew]",
            parameters,
            commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }
        public async Task<(bool IsSuccess, string Message, List<UserAccessDto> Users)> GetAllUsersForAccessRightAsync()
        {


            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

           

            // Output params from stored procedure
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);


            var result = (await conn.QueryAsync<UserAccessDto>(
            "[dbo].[stp_GetAllUserByAccessRightByEntity]",
            parameters,
            commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }

        public async Task<(bool IsSuccess, string Message, AccessRightDTO Access)> GetAccessRightByUserAndEntityAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@EntityId", entityId);
            parameters.Add("@UserId", userId);

            // Output params from stored procedure
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryFirstOrDefaultAsync<AccessRightDTO>(
            "[dbo].[stp_GetAccessRightByUserIdAndEntityId]",
            parameters,
            commandType: CommandType.StoredProcedure
            ));

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);

            
        }


        public async Task<(bool IsSuccess, string Message)> InsertAccessRightAsync(AccessRightInsertDto dto)
        {

            using var conn = _dbContext.CreateConnection(); // Your custom extension or raw ADO.NET connection

            var parameters = new DynamicParameters();
            parameters.Add("@RollId", dto.RollId);
            parameters.Add("@UserId", dto.UserId);
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@IsRead", dto.IsRead);
            parameters.Add("@IsAdd", dto.IsAdd);
            parameters.Add("@IsUpdate", dto.IsUpdate);
            parameters.Add("@IsDelete", dto.IsDelete);
            parameters.Add("@CreatedBy", dto.CreatedBy);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_InsertAccessRight]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateAccessRightAsync(AccessRightUpdateDto dto)
        {

            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@AccessRightId", dto.AccessRightId);
            parameters.Add("@RollId", dto.RollId);
            parameters.Add("@UserId", dto.UserId);
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@IsRead", dto.IsRead);
            parameters.Add("@IsAdd", dto.IsAdd);
            parameters.Add("@IsUpdate", dto.IsUpdate);
            parameters.Add("@IsDelete", dto.IsDelete);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_UpdateAccessRight]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAccessRightAsync(AccessRightDeleteDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AccessRightId", dto.AccessRightId);
            parameters.Add("@DeletedBy", dto.DeletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_DeleteAccessRightById]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message, List<UserForInsertAccessDto> Data)> GetUsersForAccessRightAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 250, direction: ParameterDirection.Output);

                var result = await conn.QueryAsync<UserForInsertAccessDto>(
                    "stp_GetUserForAccessRight",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                var isSuccess = parameters.Get<bool>("@IsSuccess");
                var message = parameters.Get<string>("@Message");

                return (isSuccess, message, result.ToList());
            
        }

        public async Task<(bool Success, string Message, AccessRightDetailsDto Data)> GetAccessRightDetailsByIdAsync(Guid AccessRightId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AccessRightId", AccessRightId);

            // Output parameters for Success and Message
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 250, direction: ParameterDirection.Output);

            // Call the stored procedure
            var result = await conn.QuerySingleOrDefaultAsync<AccessRightDetailsDto>(
                "dbo.GetAccessRightDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure);

            // Retrieve the output parameters after executing the procedure
            var isSuccess = parameters.Get<bool>("@Success");
            var message = parameters.Get<string>("@Message");

            // Return the result
            return (isSuccess, message, result);
        }

        public async Task<Tuple<bool, string>> DeleteSelectedAccessRightsAsync(DeleteAccessRightsRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AccessRightIds", request.AccessRightIds);
            parameters.Add("@DeletedBy", request.DeletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteSelectedAccessRightById", parameters, commandType: CommandType.StoredProcedure);


            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");
            return new Tuple<bool, string>(isSuccess, message);

        }


    }
}
