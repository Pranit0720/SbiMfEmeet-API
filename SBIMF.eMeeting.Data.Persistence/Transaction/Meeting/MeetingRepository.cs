using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.Meeting
{
    public class MeetingRepository : IMeetingRepository
    {
        private readonly DbContext _dbContext;

        public MeetingRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string, List<MeetingDTO>?>> GetAllMeetingsAsync()
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<MeetingDTO>(
                "stp_GetAllMeetingDetails",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<MeetingDTO>?>(isSuccess, message, result);
        }


        public async Task<Tuple<bool, string, Guid?>> AddMeetingAsync(MeetingCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingDate", dto.MeetingDate);
            parameters.Add("@MeetingVenue", dto.MeetingVenue);
            parameters.Add("@MeetingTime", dto.MeetingTime);
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            //parameters.Add("@MeetingChecker", dto.MeetingChecker);
            if (dto.SendToChecker == true)
            {

                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@MeetingChecker", dto.MeetingChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@MeetingChecker", Guid.Empty);
            }
            //parameters.Add("@SendToChecker", dto.SendToChecker);
            parameters.Add("@MeetingNumber", dto.MeetingNumber);
            parameters.Add("@Convenor", dto.Convenor);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);
            parameters.Add("@MeetingId", dbType: DbType.Guid, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_InsertMeetingDetails",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            Guid? meetingId = parameters.Get<Guid?>("@MeetingId");

            return new Tuple<bool, string,Guid?>(isSuccess, message, meetingId);
        }

        public async Task<Tuple<bool, string, MeetingSimpleDTOGetByID?>> GetMeetingByIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<MeetingSimpleDTOGetByID>(
                "stp_GetMeetingDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, MeetingSimpleDTOGetByID?>(isSuccess, message, result);
        }


        public async Task<Tuple<bool, string>> UpdateMeetingAsync(MeetingUpdateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@MeetingDate", dto.MeetingDate);
            parameters.Add("@MeetingTime", dto.MeetingTime);
            parameters.Add("@MeetingVenue", dto.MeetingVenue);
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            if (dto.SendToChecker == true)
            {

                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@MeetingChecker", dto.MeetingChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@MeetingChecker", Guid.Empty);
            }

            parameters.Add("@MeetingNumber", dto.MeetingNumber);
            parameters.Add("@Convenor", dto.Convenor);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateMeetingDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


        public async Task<Tuple<bool, string>> DeleteMeetingAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteMeetingDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


        public async Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForDraftMinutesAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);


            var result = await conn.QueryAsync<MeetingUploadDto>(
                "stp_GetMeetingsForDraftMinuteMinutes",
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
        public async Task<Tuple<bool, string, List<MeetingDto>>> GetMeetingsByUserAccessAsync(GetMeetingByUserAccessRequestDto request)
        {

            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId, DbType.Guid);
            parameters.Add("@EntityId", request.EntityId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var meetings = (await conn.QueryAsync<MeetingDto>(
                "stp_GetMeetingByUserAcess",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<MeetingDto>?>(isSuccess, message, meetings);

        }
        public async Task<ApiResponse<List<MeetingDetailsDto>>> GetMeetingDetailsByForumIdAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("ForumId", forumId, DbType.Guid);

            // Output parameters for IsSuccess and Message
            parameters.Add("IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var result = await conn.QueryAsync<MeetingDetailsDto>(
                "dbo.stp_GetMeetingDetailsByForumId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<List<MeetingDetailsDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result.AsList()

            };


        }




    }
}
