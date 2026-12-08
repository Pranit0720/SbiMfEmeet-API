using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.DraftMinute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.DraftMinute
{
    public class DraftMinuteRepository: IDraftMinuteRepository
    {
        private readonly DbContext _dbContext;

        public DraftMinuteRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResponse<List<DraftMinuteDTO>>> GetDraftMinuteByUserAccessAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);


            var result = await conn.QueryAsync<DraftMinuteDTO>(
                "stp_GetDraftMOMByUserAccess",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            return new ApiResponse<List<DraftMinuteDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result.AsList()

            };

        }

        public async Task<ApiResponse<DraftMinuteDetailsDto>> GetDraftMinutesById(Guid draftMinutesId)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@DraftMinutesId", draftMinutesId);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);


            // Call stored procedure using Dapper
            var result = await conn.QueryFirstOrDefaultAsync<DraftMinuteDetailsDto>(
                        "stp_GetDraftMinutesById",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

            // Dapper will map the output parameters automatically
            return new ApiResponse<DraftMinuteDetailsDto>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result

            };

        }
        public async Task<ApiResponse<object>> InsertDraftMinuteAsync(InsertDraftMinuteRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@DraftMinute", request.DraftMinute);
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@EncryptionKey", request.EncryptionKey);
            parameters.Add("@DraftMOMName", request.DraftMOMName);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_InsertDraftMinutes",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };

        }

        public async Task<ApiResponse<object>> UpdateDraftMinuteAsync(UpdateDraftMinuteRequest request)
        {

            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@DraftMinutesId", request.DraftMinutesId);
            parameters.Add("@DraftMinute", request.DraftMinute);
            parameters.Add("@DraftMOMName", request.DraftMOMName);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@EncryptionKey", request.EncryptionKey);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_UpdateDraftMinutesById]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };

        }

        public async Task<ApiResponse<object>> DeleteDraftMinuteAsync(DraftMinuteDeleteDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@DraftMinutesId", dto.DraftMinuteId);
            parameters.Add("@DeletedBy", dto.DeletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteDraftMinutes",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };

        }




    }
}
