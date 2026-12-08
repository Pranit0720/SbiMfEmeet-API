using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Email;
using SBIMF.eMeeting.Interface.Transaction.Email;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.Email
{
    public class EmailHistoryRepository: IEmailHistoryRepository
    {
        private readonly DbContext _dbContext;

        public EmailHistoryRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResponse<object>> InsertEmailHistoryAsync(EmailHistoryRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
                parameters.Add("@Subject", request.Subject);
                parameters.Add("@Body", request.Body);
                parameters.Add("@Sender", request.Sender);
                parameters.Add("@Receiver", request.Receiver);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@CC", request.CC);
                parameters.Add("@MeetingId", request.MeetingId);

                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

                await conn.ExecuteAsync("stp_InsertEmailHistory", parameters, commandType: CommandType.StoredProcedure);

                return new ApiResponse<object>
                {
                    IsSuccess = parameters.Get<bool>("@IsSuccess"),
                    Message = parameters.Get<string>("@Message")
                };
            
        }
        public async Task<ApiResponse<List<EmailHistoryResponse>>> GetEmailHistoryAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Meeting", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<EmailHistoryResponse>(
                "stp_GetEmailHistory",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<EmailHistoryResponse>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result
            };
        }
    }
}
