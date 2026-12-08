using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.Infra.Helper;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Interface;

namespace SBIMF.eMeeting.Data.Persistence
{
    public class EntityRepository : IEntityRepository
    {
        private readonly DbContext _dbContext;

        public EntityRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string, List<EntityDTO>?>> GetAllEntities()
        {
            using var conn =  _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<EntityDTO>(
                "stp_GetAllEntities",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<EntityDTO>?>(isSuccess, message, result);
        }



        public async Task<Tuple<bool, string>> AddEntityAsync(EntityCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityName", dto.EntityName);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@EntityShortName", dto.EntityShortName);
            parameters.Add("@EntityLogo", dto.EntityLogo);
            parameters.Add("@EntityChecker", dto.EntityChecker);
            parameters.Add("@ApproveBy", dto.ApproveBy);
            parameters.Add("@EntityMeeting", dto.EntityMeeting);
            parameters.Add("@DeclineReason", dto.DeclineReason);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);
            parameters.Add("@IsApproved", "Approved");

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_CreateEntity", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateEntityAsync(UpdateEntityDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@EntityName", dto.EntityName);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@EntityShortName", dto.EntityShortName);
            parameters.Add("@IsEnable", dto.IsEnable);
            parameters.Add("@EntityLogo", dto.EntityLogo); 
            parameters.Add("@EntityChecker", dto.EntityChecker);
            parameters.Add("@EntityMeeting", dto.EntityMeeting);
            parameters.Add("@SendToChecker", dto.SendToChecker);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);

            // Output parameters
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateEntityDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<Tuple<bool, string>> DeleteEntityAsync(Guid entityId,Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteEntityById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message, EntityDTO? Entity)> GetEntityByIdAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var entity = await conn.QueryFirstOrDefaultAsync<EntityDTO>(
                "stp_GetEntityDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, entity);
        }

        public async Task<Tuple<bool, string, string?>> GetEntityIdsByUserIdAsync(Guid userId)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                var entities = (await connection.QueryAsync<UserEntityDto>(
                    "stp_GetEntityByUserId",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                // Combine EntityIds into a comma-separated string
                var entityIds = string.Join(",", entities.Select(e => e.EntityId));

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string, string?>(isSuccess, message, entityIds);
            }
        }

    }

}
