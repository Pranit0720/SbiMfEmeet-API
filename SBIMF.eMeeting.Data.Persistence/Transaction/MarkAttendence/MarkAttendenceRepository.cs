using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;
using SBIMF.eMeeting.Interface.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.MarkAttendence
{
    public class MarkAttendenceRepository : IMarkAttendenceRepository
    {
        private readonly DbContext _dbContext;

        public MarkAttendenceRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(bool IsSuccess, string Message, List<MarkAttendenceDTO> Users)> GetUsersByMeetingIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var users = (await conn.QueryAsync<MarkAttendenceDTO>(
                "stp_GetUserByForumAccessForAttendance",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, users);
        }

        public async Task<(bool IsSuccess, string Message)> InsertOrUpdateAttendanceAsync(InsertOrUpdateAttendanceDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@UserId", dto.UserId);
            parameters.Add("@Attendance", dto.Attendance);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_InsertOrUpdateAttendance",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message, List<AttendanceDataDTO> Users)> GetAttendanceDataByMeetingAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 400, direction: ParameterDirection.Output);

            var users = (await conn.QueryAsync<AttendanceDataDTO>(
                "stp_GetAttendanceDataByMeeting",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, users);
        }


    }
}
