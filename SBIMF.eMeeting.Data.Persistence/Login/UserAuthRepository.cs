using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.Interface.Login;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Login
{
    public class UserAuthRepository : IUserAuthRepository
    {
        private readonly DbContext _dbContext;

        public UserAuthRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<Tuple<bool, string, UserDetailDTO?>> UserLogin(UserAuthRequestDTO userAuthRequestDTO)
        {
            using var conn =  _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserName", userAuthRequestDTO.userName);
            parameters.Add("@Password", userAuthRequestDTO.password);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<UserDetailDTO>(
                "stp_UserLogin",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, UserDetailDTO?>(isSuccess, message, result);
        }


        public async Task<Tuple<bool, string>> UpdateToken(Guid userId, string token)
        {
            using var conn =  _dbContext.CreateConnection();
                
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Token", token);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateUserToken", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string?>(isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<UserEntityDto>?>> GetEntityIdsByUserIdAsync(Guid userId)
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

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string, List<UserEntityDto>?>(isSuccess, message, entities);
            }
        }

        public async Task<Tuple<bool, string>> ChangeUserPasswordAsync(ChangeUserPasswordRequest request)
        {
           
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@OldPassword", request.OldPassword);
            parameters.Add("@NewPassword", request.NewPassword);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 1000, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_ChangeUserPassword",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);

        }

        public async Task<Tuple<bool, string, string?>> ExecuteOtpAsync(UserOtpRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Action", request.Action);
            parameters.Add("@OTP", request.OTP);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            string? generatedOtp = null;

            // Execute SP
            if (request.Action.Equals("Generate", StringComparison.OrdinalIgnoreCase))
            {
                // If generating, SP returns OTP in result set
                generatedOtp = await conn.QueryFirstOrDefaultAsync<string>(
                    "stp_UserOtp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            else
            {
                // If verifying, no result set expected
                await conn.ExecuteAsync(
                    "stp_UserOtp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, string?>(isSuccess, message, generatedOtp);
        }



    }
}
