using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.DTO.Transaction.Notice;
using SBIMF.eMeeting.Interface.Transaction.Notice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.Notice
{
    public class NoticeRepository : INoticeRepository
    {
        private readonly DbContext _dbContext;

        public NoticeRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string>> AddNoticeAsync(NoticeCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@NoticeMessage", dto.NoticeMessage);
            parameters.Add("@CreatedBy", dto.CreatedBy);

            if (dto.SendToChecker == true)
            {
                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@NoticeChecker", dto.NoticeChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@NoticeChecker", Guid.Empty);
            }


            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertNotice", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }
        public async Task<Tuple<bool, string, NoticeDTOGetByID?>> GetNoticeByIdAsync(Guid noticeId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@NoticeId", noticeId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<NoticeDTOGetByID>(
                "stp_GetNoticeById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, NoticeDTOGetByID?>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string>> UpdateNoticeAsync(NoticeUpdateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@NoticeId", dto.NoticeId);
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@NoticeMessage", dto.NoticeMessage);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            //parameters.Add("@SendToChecker", dto.SendToChecker);
            if (dto.SendToChecker == true)
            {
                    
                parameters.Add("@SendToChecker", "Pending");
                parameters.Add("@NoticeChecker", dto.NoticeChecker);
            }
            else
            {
                parameters.Add("@SendToChecker", "Approved");
                parameters.Add("@NoticeChecker", dto.NoticeChecker);

            }

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateNotice",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }




        public async Task<Tuple<bool, string, NoticeResponseDto?>> GetNoticeByMeetingIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<NoticeResponseDto>(
                "stp_GetNoticeByMeetingId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, NoticeResponseDto?>(isSuccess, message, result);
        }

    }
}

