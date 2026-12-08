using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;
using SBIMF.eMeeting.Interface.Transaction.AboutUs;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.AboutUs
{
    public class AboutUsRepository : IAboutUsRepository
    {
        private readonly DbContext _dbContext;

        public AboutUsRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(bool IsSuccess, string Message, AboutUsDTO? AboutUs)> GetByEntityIdAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var aboutUs = await conn.QueryFirstOrDefaultAsync<AboutUsDTO>(
                "stp_GetAboutUsByEntityId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, aboutUs);
        }

        public async Task<(bool IsSuccess, string Message)> InsertAsync(CreateAboutUsDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Text", dto.Text);
            parameters.Add("@Image", dto.Image);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@ModifiedBy", dto.ModifiedBy);
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertAboutUs", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateAsync(UpdateAboutUsDto dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AboutUsId", dto.AboutUsId);
            parameters.Add("@Text", dto.Text);
            parameters.Add("@Image", dto.Image);
            parameters.Add("@ModifiedBy", dto.ModifiedBy);
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateAboutUs", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(int aboutUsId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AboutUsId", aboutUsId);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteAboutUs", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }
    }
}
