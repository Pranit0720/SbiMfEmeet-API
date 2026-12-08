using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Circular;
using SBIMF.eMeeting.Interface.Transaction.Circular;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.Circular
{
    public class CircularResolutionRepository : ICircularResolutionRepository
    {

        private readonly DbContext _dbContext;

        public CircularResolutionRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<Tuple<bool, string, CircularResolutionDetailsDto>> GetCircularResolutionDetailsByIdAsync(GetCircularByIdRequestDTO circular)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CircularId", circular.CircularId);

            // output params
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<CircularResolutionDetailsDto>(
                "stp_GetCircularResolutionDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, CircularResolutionDetailsDto?>(isSuccess, message, result);
        }
        public async Task<ApiResponse<List<CircularResolutionFeedbackDTO>>> GetCircularResolutionDetailsWithFeedbackAsync(Guid circularResolutionId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CircularResolutionId", circularResolutionId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var data = (await conn.QueryAsync<CircularResolutionFeedbackDTO>(
                "[dbo].[stp_GetCircularResolutionDetailsByIdWithFeedBack]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<CircularResolutionFeedbackDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = data
            };
        }

        public async Task<ApiResponse<List<CircularResolutionFeedbackForViewDTO>>> GetAllCircularResolutionForViewAsync(Guid circularResolutionId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CircularResolutionId", circularResolutionId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var data = (await conn.QueryAsync<CircularResolutionFeedbackForViewDTO>(
                "[dbo].[stp_GetAllCircularResolutionForView]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<CircularResolutionFeedbackForViewDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = data
            };
        }

        public async Task<ApiResponse<List<CircularResolutionByForumDTO>>> GetAllCircularResolutionByForumIdAsync(Guid forumId, string year)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);
            parameters.Add("@Year", year);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var data = (await conn.QueryAsync<CircularResolutionByForumDTO>(
                "[dbo].[stp_GetAllCircularResolutionByForumId]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<CircularResolutionByForumDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = data
            };
        }





        public async Task<Tuple<bool, string, List<CircularResolutionDto>>> GetCircularResolutionsByForumIdAsync(Guid forumId)
        {
        
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", forumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<CircularResolutionDto>(
                "stp_GetAllCircularResolutionDetailsByForumId",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();


            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<CircularResolutionDto>>(isSuccess, message, result);
        
        }


        public async Task<Tuple<bool, string>> InsertCircularResolutionAsync(InsertCircularResolutionRequestDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@CircularTitle", dto.CircularTitle);
            parameters.Add("@CircularFile", dto.CircularFile);
            parameters.Add("@IsApproved", dto.IsApproved);
            parameters.Add("@CheckerId", dto.CheckerId);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            if(dto.CircularResolutionNumber == null)
            {
                parameters.Add("@CircularResolutionNumber", Guid.Empty);
            }
            else
            {
                parameters.Add("@CircularResolutionNumber", dto.CircularResolutionNumber);
            }
            parameters.Add("@EndDate", dto.EndDate);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);
            parameters.Add("@CircularUser", dto.CircularUser);

            // output parameters
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_InsertCircularResolution",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> UpdateCircularResolutionAsync(UpdateCircularResolutionRequest request)
        {

            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CircularId", request.CircularId);
            parameters.Add("@ForumId", request.ForumId);
            parameters.Add("@CircularTitle", request.CircularTitle);
            parameters.Add("@CircularFile", request.CircularFile);
            parameters.Add("@CheckerId", request.CheckerId);
            parameters.Add("@IsApproved", request.IsApproved);
            parameters.Add("@UpdatecBy", request.UpdatecBy);
            parameters.Add("@CircularResolutionNumber", request.CircularResolutionNumber);
            parameters.Add("@EndDate", request.EndDate);
            parameters.Add("@CircularImage", request.CircularImage);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateCircularResolutionDetails", 
                parameters, 
                commandType: CommandType.StoredProcedure
                );

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess,message);
        }

        public async Task<Tuple<bool, string>> DeleteCircularResolutionAsync(deleteCircularRequest dto)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CircularId", dto.circularId);
            parameters.Add("@DeletedBy", dto.deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteCircularResoltion",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");

            return new Tuple<bool, string> (isSuccess, message);
        }

    }
}
