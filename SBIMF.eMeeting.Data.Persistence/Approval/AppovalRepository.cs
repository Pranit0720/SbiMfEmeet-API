using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.Interface.Approval;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Approval
{
    public class AppovalRepository : IAppovalRepository
    {
        private readonly DbContext _dbContext;

        public AppovalRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string, List<UnapprovedForumDto>?>> GetAllUnapprovedForumAsync(Guid checkerId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CheckerId", checkerId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedForumDto>(
                "stp_GetAllUnApprovedForum",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedForumDto>?>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string, List<UnapprovedUserDto>?>> GetAllUnapprovedUsersAsync(Guid checkerId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CheckerId", checkerId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedUserDto>(
                "stp_GetAllUnApporvedUser",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedUserDto>?>(isSuccess, message, result);

        }

        public async Task<Tuple<bool, string, List<UnapprovedMeetingResponseDto>>> GetUnapprovedMeetingsAsync(Guid checkerId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CheckerId", checkerId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedMeetingResponseDto>(
                "stp_GetUnapprovedMeeting",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedMeetingResponseDto>?>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string, List<UnapprovedNoticeDto>?>> GetAllUnapprovedNoticesAsync(Guid userId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedNoticeDto>(
                "stp_GetAllUnApprovedNotice",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedNoticeDto>?>(isSuccess, message, result);
        }


        public async Task<Tuple<bool, string, List<UnapprovedAgendaMeetingDto>?>> GetMeetingIdOfUnapprovedAgendaAsync(Guid userId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedAgendaMeetingDto>(
                "stp_GetMeetingIdOfUnapprovedAgenda",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedAgendaMeetingDto>?>(isSuccess, message, result);
        }



        public async Task<Tuple<bool, string, List<UnapprovedMinuteDto>>> GetUnapprovedMinutesAsync(Guid userId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UnapprovedMinuteDto>(
                "stp_GetUnApporvedMinutes",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<UnapprovedMinuteDto>?>(isSuccess, message, result);
        }


        public async Task<Tuple<bool, string >> ApproveOrRejectAsync(ApproveRejectRequest request)
        {
                using var conn = _dbContext.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", request.UserId);
                parameters.Add("@Transaction", request.Transaction);
                parameters.Add("@Action", request.Action);
                parameters.Add("@Id", request.Id);
                parameters.Add("@Enable", request.Enable);
                parameters.Add("@DeclineReson", request.DeclineReason ?? string.Empty);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

                await conn.ExecuteAsync(
                    "stp_ApproveReject", 
                    parameters, 
                    commandType: CommandType.StoredProcedure
                );
            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);


        }

        public async Task<Tuple<bool, string, PendingDetailsResponseDto?>> GetPendingDetailsAsync(GetPendingDetailsRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 1000, direction: ParameterDirection.Output);

            using var multi = await conn.QueryMultipleAsync(
                "stp_GetPendingDetails",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var response = new PendingDetailsResponseDto
            {
                Users = (await multi.ReadAsync<PendingUserDto>()).ToList(),
                Forums = (await multi.ReadAsync<PendingForumDto>()).ToList(),
                Meetings = (await multi.ReadAsync<PendingMeetingDto>()).ToList(),
                Notices = (await multi.ReadAsync<PendingNoticeDto>()).ToList(),
                Agendas = (await multi.ReadAsync<PendingAgendaDto>()).ToList(),
                Minutes = (await multi.ReadAsync<PendingMinuteDto>()).ToList(),
            };

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, PendingDetailsResponseDto?>(isSuccess, message, response);
        }


    }
}
