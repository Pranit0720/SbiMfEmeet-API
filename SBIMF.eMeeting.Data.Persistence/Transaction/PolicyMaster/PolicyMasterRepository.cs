using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.Transaction.PolicyMaster;
using SBIMF.eMeeting.Interface.Transaction.PolicyMaster;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.PolicyMaster
{
    public class PolicyMasterRepository : IPolicyMasterRepository
    {
        private readonly DbContext _dbContext;
        public PolicyMasterRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string>> AddPolicyMasterAsync(PolicyMasterCreateDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@Title", dto.Title);
            parameters.Add("@PDFName", dto.PDFName);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@UpdateBy", dto.CreatedBy);
            parameters.Add("@EncryptionKey", dto.EncryptionKey ?? "LTrx5Yi2NJstOvHliLY0my068eWItjSbLTrx5Yi2NJuYjqomhKaVHg==");
            parameters.Add("@Date", dto.Date);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertPolicy", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


        public async Task<Tuple<bool, string>> DeletePolicyMasterAsync(Guid policyId, Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PolicyId", policyId);              // ✅ corrected name
            parameters.Add("@DeletedBy", deletedBy);            // ✅ matches SP
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeletePolicy",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }


        public async Task<ApiResponse<List<PolicyMasterDto>>> GetAllPolicyMaster(Guid entityId, int pageSize = 10, int pageIndex = 0)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId, DbType.Guid);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@PageIndex", pageIndex, DbType.Int32);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<PolicyMasterDto>(
                "stp_GetPolicy",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new ApiResponse<List<PolicyMasterDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = result?.ToList()
            };
        }


        public async Task<(bool IsSuccess, string Message, PolicyMasterDto? policyMasterDto)> GetPolicyMasterByIdAsync(Guid policyId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PolicyId", policyId); // ✅ corrected name
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var policy = await conn.QueryFirstOrDefaultAsync<PolicyMasterDto>(
                "stp_GetPolicyId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, policy);
        }


        public async Task<Tuple<bool, string>> UpdatePolicyMasterAsync(PolicyMasterUpdateDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PolicyId", dto.PolicyId);
            parameters.Add("@Title", dto.Title);
            parameters.Add("@Date", dto.Date);
            parameters.Add("@UpdateBy", dto.UpdateBy);
            parameters.Add("@PDFName", dto.PDFName);
            parameters.Add("@EntityId", dto.EntityId);

            // Output parameters
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdatePolicy", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

    }
}
