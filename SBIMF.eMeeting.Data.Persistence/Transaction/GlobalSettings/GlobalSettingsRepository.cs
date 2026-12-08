using Dapper;
using System.Data;
using SBIMF.eMeeting.DTO.Transaction.GlobalSettings;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;
using SBIMF.eMeeting.Interface.Transaction.GlobalSettings;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.GlobalSettings
{
    public class GlobalSettingsRepository : IGlobalSettingsRepository
    {
        private readonly DbContext _dbContext;

        public GlobalSettingsRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<(bool IsSuccess, string Message, List<GlobalSettingsDTO> globalSettings)> GetAllGlobalSettings(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<GlobalSettingsDTO>(
                "stp_GetAllGlobalSettings",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }

        public async Task<(bool IsSuccess, string Message, GlobalSettingsDTO globalSettings)> GetGlobalSettingsById(Guid globalSettingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", globalSettingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var result = await conn.QueryFirstOrDefaultAsync<GlobalSettingsDTO>(
                "stp_GetGlobalSettingsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, result);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateGlobalSettings(UpdateGlobalSettingsDTO updateGlobalSettingsDTO)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", updateGlobalSettingsDTO.Id);
            parameters.Add("@iPadAppOfflineAccessLimit", updateGlobalSettingsDTO.iPadAppOfflineAccessLimit);
            parameters.Add("@MeetingExpiry", updateGlobalSettingsDTO.MeetingExpiry);
            parameters.Add("@PastMeetingCount", updateGlobalSettingsDTO.PastMeetingCount);
            parameters.Add("@PastMOMCount", updateGlobalSettingsDTO.PastMOMCount);
            parameters.Add("@IsDataShare", updateGlobalSettingsDTO.IsDataShare);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var result = await conn.ExecuteAsync(
                "stp_UpdateGlobalSettings",
                parameters,
                commandType: CommandType.StoredProcedure
            ); 

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message);
        }
    }
}
