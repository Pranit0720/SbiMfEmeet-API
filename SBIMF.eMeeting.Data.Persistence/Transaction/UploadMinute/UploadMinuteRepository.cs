using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.UploadMinute
{
    public class UploadMinuteRepository : IUploadMinuteRepository
    {
        private readonly DbContext _dbContext;

        public UploadMinuteRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResponse<List<UploadMinuteDTO>>> GetAllUploadMinutesAsync()
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                var data = (await conn.QueryAsync<UploadMinuteDTO>(
                    "stp_GetAllUploadMinutes",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();


                return new ApiResponse<List<UploadMinuteDTO>>{ 
                    IsSuccess = parameters.Get<bool>("@IsSuccess"),
                    Message = parameters.Get<string>("@Message"),
                    Data= data
                        
                };
            
        }
        public async Task<ApiResponse<UploadMinuteDto>> GetMinutesByMeetingId(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 4000, direction: ParameterDirection.Output);

            // Execute the stored procedure and get the result asynchronously
            var result = await conn.QueryFirstOrDefaultAsync<UploadMinuteDto>(
                "[dbo].[stp_GetMinutesByMeetingId]",
                parameters,
                commandType: CommandType.StoredProcedure);

            // Get the output parameters after the query execution
            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new ApiResponse<UploadMinuteDto>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = result
            };
        }


        public async Task<ApiResponse<object>> InsertUploadMinuteAsync(UploadMinuteInsertDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
                parameters.Add("@UploadFile", dto.UploadFile);
                parameters.Add("@MeetingId", dto.MeetingId);
                parameters.Add("@CreatedBy", dto.CreatedBy);

            if (dto.SendToChecker == true)
            {

                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@UplaodMinuteChecker", dto.UplaodMinuteChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@UplaodMinuteChecker", Guid.Empty);
            }
    
            parameters.Add("@EncryptionKey", dto.EncryptionKey);

                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                await conn.ExecuteAsync(
                    "stp_InsertUploadMinutes",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );


            return new ApiResponse<object>
            {
                 IsSuccess = parameters.Get<bool>("@IsSuccess"),
                 Message = parameters.Get<string>("@Message")

            }; 
            
        }


        public async Task<ApiResponse<object>> UpdateUploadMinuteAsync(UploadMinuteUpdateDto dto)
        {

            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
                parameters.Add("@UploadMinuteId", dto.UploadMinuteId);
                parameters.Add("@UploadFile", dto.UploadFile);
                // parameters.Add("@MeetingId", dto.MeetingId); // commented out per SP
                parameters.Add("@UpdatedBy", dto.UpdatedBy);
            if (dto.SendToChecker == true)
            {

                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@UplaodMinuteChecker", dto.UplaodMinuteChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@UplaodMinuteChecker", Guid.Empty);
            }
            parameters.Add("@EncryptionKey", dto.EncryptionKey);

                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                await conn.ExecuteAsync(
                    "stp_UpdateUploadMinutesById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };

        }


        public async Task<ApiResponse<object>> DeleteUploadMinuteAsync(UploadMinuteDeleteDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
                parameters.Add("@UploadMinuteId", dto.UploadMinuteId);
                parameters.Add("@DeletedBy", dto.DeletedBy);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                await conn.ExecuteAsync(
                    "stp_DeleteUploadMinutes",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };

        }


        public async Task<ApiResponse<UploadMinuteAccessDto>> GetUploadMinutesById(Guid uploadMinutesId)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@UploadMinutesId", uploadMinutesId);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);


            // Call stored procedure using Dapper
            var result = await conn.QueryFirstOrDefaultAsync<UploadMinuteAccessDto>(
                        "stp_GetUploadMinutesById",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

            // Dapper will map the output parameters automatically
            return new ApiResponse<UploadMinuteAccessDto>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result

            };

        }




        public async Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForUploadMinutesAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
                parameters.Add("@ForumId", forumId);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);

               
                    var result = await conn.QueryAsync<MeetingUploadDto>(
                        "stp_GetMeetingsForUploadMinutes",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

            

            return new ApiResponse<List<MeetingUploadDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result.AsList()

            };

        }



        public async Task<ApiResponse<List<UploadMinuteAccessDto>>> GetUploadMinutesByUserAccessAsync(Guid userId, Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@EntityId", entityId);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);

                
                    var result = await conn.QueryAsync<UploadMinuteAccessDto>(
                        "stp_GetUploadMinutesByUserAccess",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );


            return new ApiResponse<List<UploadMinuteAccessDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result.AsList()

            };

        }


    }



}
