using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface.Exceptions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.ExceptionRepo
{
        public class ErrorLogRepository : IErrorLogRepository
        {
            private readonly DbContext _dbContext;

            public ErrorLogRepository(DbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public async Task<Tuple<bool, string>> AddAsync(ErrorLogDto log)
            {
                using var conn = _dbContext.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@UserId", log.UserId);
                parameters.Add("@UserName", log.UserName);
                parameters.Add("@Path", log.Path);
                parameters.Add("@HttpMethod", log.HttpMethod);
                parameters.Add("@ErrorMessage", log.ErrorMessage);
                parameters.Add("@ExceptionType", log.ExceptionType);
                parameters.Add("@StackTrace", log.StackTrace);
                parameters.Add("@Severity", log.Severity);
                parameters.Add("@Source", log.Source);
                parameters.Add("@StatusCode", log.StatusCode);
                parameters.Add("@IpAddress", log.IpAddress);
                parameters.Add("@InnerException", log.InnerException);
                parameters.Add("@AdditionalData", log.AdditionalData);

                // Output parameters from SP
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

                await conn.ExecuteAsync(
                    "dbo.stp_LogError",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string>(isSuccess, message);
            }
      }
 }
