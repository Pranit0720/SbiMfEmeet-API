using Dapper;
using Microsoft.Data.SqlClient;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.Infra.Helper;
using SBIMF.eMeeting.Interface.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Master.UserMaster
{
    public class UserMasterRepository : IUserMasterRepository
    {
        private readonly DbContext _dbContext;

        public UserMasterRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<Tuple<bool, string, List<UserDto>>> GetAllUserDetailsByEntityAsync(Guid entityId)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var users = (await connection.QueryAsync<UserDto>(
                "[dbo].[stp_GetAllUserDetailsByEntity]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }

        public async Task<Tuple<bool, string>> InsertUserDetails(UserCreateDto userDto)
        {
            AesEncryption.DecryptString(userDto.EntityId);
            //AesEncryption.DecryptString(userDto.DeleteEntityId);
            using var connection = _dbContext.CreateConnection();



            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", Guid.NewGuid());
                parameters.Add("@FirstName", userDto.FirstName);
                parameters.Add("@LastName", userDto.LastName);
                //parameters.Add("@EmailId", userDto.EmailId);
                parameters.Add("@UserName", userDto.UserName);
                parameters.Add("@Password", userDto.Password);
                //parameters.Add("@MoblieNo", userDto.MoblieNo);
                parameters.Add("@PANNo", string.IsNullOrEmpty(userDto.PANNo) ? "mI6qJoSmlR4=" : userDto.PANNo);
                parameters.Add("@CreatedBy", userDto.CreatedBy);
                parameters.Add("@UpdatedBy", userDto.UpdatedBy);
                parameters.Add("@IsActive", true);
                parameters.Add("@EntityId", userDto.EntityId);
                parameters.Add("@Photograph", userDto.Photograph);
                parameters.Add("@OfficeAddress", userDto.OfficeAddress);
                parameters.Add("@ResidentialAddress", userDto.ResidentialAddress);
                parameters.Add("@DINNumber", userDto.DINNumber);
                parameters.Add("@OfficePhone", userDto.OfficePhone);
                parameters.Add("@ResidencePhone", userDto.ResidencePhone);
                parameters.Add("@Moblie", userDto.Moblie);
                parameters.Add("@EmailID1", userDto.EmailID1);
                parameters.Add("@EmailID2", userDto.EmailID2);
                parameters.Add("@SecretaryName", userDto.SecretaryName);
                parameters.Add("@SecretaryResidentalPhone", userDto.SecretaryResidentalPhone);
                parameters.Add("@SecretaryOfficePhone", userDto.SecretaryOfficePhone);
                parameters.Add("@SecretaryMobile", userDto.SecretaryMobile);
                parameters.Add("@SecretaryEmailID1", userDto.SecretaryEmailID1);
                parameters.Add("@SecretaryEmailID2", userDto.SecretaryEmailID2);
                parameters.Add("@Designation", userDto.Designation);
                parameters.Add("@IsMaker", userDto.IsMaker);
                parameters.Add("@IsChecker", userDto.IsChecker);
                parameters.Add("@EnabledOnIpad", userDto.EnabledOnIpad);
                parameters.Add("@EnabledOnWebApp", userDto.EnabledOnWebApp);

                parameters.Add("@Prefix", userDto.Prefix);
                if (userDto.SendToChecker == true)
                {

                    parameters.Add("@SendToChecker", "Pending");
                    parameters.Add("@UserChecker", userDto.UserChecker);
                }
                else
                {
                    parameters.Add("@SendToChecker", "Approved");
                    parameters.Add("@UserChecker", Guid.Empty);
                }
                parameters.Add("@MiddleName", userDto.MiddleName);
                parameters.Add("@IsDirector", userDto.IsDirector);
                //parameters.Add("@ChairmanEntityId", userDto.ChairmanEntityId);

                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "[dbo].[stp_InsertUserDetails]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string>(isSuccess, message);
            }

        }

        public async Task<Tuple<bool, string>> UpdateUserDetails(UserUpdateDto userDto)
        {
            //AesEncryption.DecryptString(userDto.EntityId);
            //AesEncryption.DecryptString(userDto.DeleteEntityId);
            using var connection = _dbContext.CreateConnection();
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", userDto.userId);
                parameters.Add("@FirstName", userDto.FirstName);
                parameters.Add("@LastName", userDto.LastName);
                //parameters.Add("@EmailId", userDto.EmailId);
                parameters.Add("@UserName", userDto.UserName);
                parameters.Add("@Password", userDto.Password);
                //parameters.Add("@MoblieNo", userDto.MoblieNo);

                //parameters.Add("@CreatedBy", userDto.CreatedBy);
                parameters.Add("@UpdatedBy", userDto.UpdatedBy);
                //parameters.Add("@IsActive", userDto.IsActive);

                parameters.Add("@Photograph", userDto.Photograph);
                parameters.Add("@OfficeAddress", userDto.OfficeAddress);
                parameters.Add("@ResidentialAddress", userDto.ResidentialAddress);
                parameters.Add("@DINNumber", userDto.DINNumber);
                parameters.Add("@PANNo", string.IsNullOrEmpty(userDto.PANNo) ? "mI6qJoSmlR4=" : userDto.PANNo);
                parameters.Add("@OfficePhone", userDto.OfficePhone);
                parameters.Add("@ResidencePhone", userDto.ResidencePhone);
                parameters.Add("@Moblie", userDto.Moblie);
                parameters.Add("@EmailID1", userDto.EmailID1);
                parameters.Add("@EmailID2", userDto.EmailID2);
                parameters.Add("@SecretaryName", userDto.SecretaryName);
                parameters.Add("@SecretaryResidentalPhone", userDto.SecretaryResidentalPhone);
                parameters.Add("@SecretaryOfficePhone", userDto.SecretaryOfficePhone);
                parameters.Add("@SecretaryMobile", userDto.SecretaryMobile);
                parameters.Add("@SecretaryEmailID1", userDto.SecretaryEmailID1);
                parameters.Add("@SecretaryEmailID2", userDto.SecretaryEmailID2);
                parameters.Add("@Designation", userDto.Designation);
                parameters.Add("@EntityId", userDto.EntityId);
                parameters.Add("@DeleteEntityId", userDto.DeleteEntityId);
                parameters.Add("@IsMaker", userDto.IsMaker);
                parameters.Add("@IsChecker", userDto.IsChecker);
                parameters.Add("@IsEnabledOnIpad", userDto.EnabledOnIpad);
                parameters.Add("@IsEnabledOnWebApp", userDto.EnabledOnWebApp);


                parameters.Add("@Prefix", userDto.Prefix);
                if (userDto.SendToChecker == true)
                {

                    parameters.Add("@SendToChecker", "Pending");
                    parameters.Add("@UserChecker", userDto.UserChecker);
                }
                else
                {
                    parameters.Add("@SendToChecker", "Approved");
                    parameters.Add("@UserChecker", Guid.Empty);
                }
                parameters.Add("@MiddleName", userDto.MiddleName);
                parameters.Add("@IsDirector", userDto.IsDirector);
                //parameters.Add("@ChairmanEntityId", userDto.ChairmanEntityId);

                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "[dbo].[stp_UpdateUserById]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string>(isSuccess, message);
            }
        }


        public async Task<Tuple<bool, string, UserGetById?>> GetUserByUserNameAsync(Guid UserId)
        {
            using (var connection = _dbContext.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", UserId);
                parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);


                var user = (await connection.QueryFirstOrDefaultAsync<UserGetById?>(
                "[dbo].[stp_GetUserByUserId]",
                parameters,
                commandType: CommandType.StoredProcedure));


                //using (var multi = await connection.QueryMultipleAsync(
                //    "stp_GetUserByUserName",
                //    parameters,
                //    commandType: CommandType.StoredProcedure))
                //{
                //    // If your SP always returns one row (when found)
                //    user = await multi.ReadFirstOrDefaultAsync<UserGetById>();
                //}

                bool isSuccess = parameters.Get<bool>("@IsSuccess");
                string message = parameters.Get<string>("@Message");

                return new Tuple<bool, string, UserGetById>(isSuccess, message, user);
            }
        }

        public async Task<Tuple<bool, string>> DeleteUserByIdAsync(Guid userId)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "stp_DeleteUserById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<UserDto>?>> GetAllCheckerDetailsByEntityIdAsync(Guid entityId)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var users = (await connection.QueryAsync<UserDto>(
                "[dbo].[stp_GetAllCkeckerByEntity]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }

        public async Task<Tuple<bool, string>> DeleteMultipleUsersByIds(string userIds, Guid deletedBy)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserIds", userIds);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // Execute the stored procedure to delete the users
            await connection.ExecuteAsync(
                "stp_DeleteSelectedUserById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


        public async Task<Tuple<bool, string, List<UserDto>>> GetAllUserDetailsAsync()
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var users = (await connection.QueryAsync<UserDto>(
                "[dbo].[stp_GetAllUsers]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }


        public async Task<Tuple<bool, string, List<UserDto>>> GetAllActiveUserDetailsAsync()
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var users = (await connection.QueryAsync<UserDto>(
                "[dbo].[stp_GetAllActiveUsers]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }

        public async Task<Tuple<bool, string, List<UserForForumDto>>> GetUsersForUserForumByEntityAsync(Guid entityId)
        {
            using var connection = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var users = (await connection.QueryAsync<UserForForumDto>(
                "stp_GetUserForUserForumByEntity",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }

        public async Task<Tuple<bool, string, List<UserForForumDto>>> GetAllCheckersByEntityAndForumAsync(Guid entityId, Guid forumId)
        {
            using var connection = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@ForumId", forumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);


            var result = await connection.QueryAsync<UserForForumDto>(
                "stp_GetAllCkeckerByEntityANdForum",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");



            return Tuple.Create(isSuccess, message, result.AsList());
        }

        public async Task<Tuple<bool, string, List<UserByForumAceessDto>>> GetUsersByForumAccessAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);

            // Output params
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var users = (await conn.QueryAsync<UserByForumAceessDto>(
                "stp_GetUserByForumAccess",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, users);
        }

        public async Task<(bool IsSuccess, string Message, List<UserEmailNotificationDto>? Data)> GetUsersByEmailNotificationsAsync(Guid forumId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<UserEmailNotificationDto>(
                "stp_GetUserByEmailNofications",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }


    }
}
