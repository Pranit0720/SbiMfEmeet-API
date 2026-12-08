using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.AgendaAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using System.Data.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;

namespace SBIMF.eMeeting.Data.Persistence.Transaction
{
    public class AgendaAccessRepository: IAgendaAccessRepository
    {
        private readonly DbContext _dbContext;

        public AgendaAccessRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResponse<List<AgendaAccessDTO>>> GetAgendaAccessByUserAccessAsync(Guid userId, Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);


            var result = await conn.QueryAsync<AgendaAccessDTO>(
                "stp_GetUserAgenda",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            return new ApiResponse<List<AgendaAccessDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result.AsList()

            };

        }
        public async Task<ApiResponse<object>> InsertAgendaAccessAsync(InsertAgendaAccessRequest dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", dto.UserId);
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@AgendaIds", dto.AgendaIds);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);

            // Call the stored procedure
            await conn.ExecuteAsync("stp_InsertAgendaAccess", parameters, commandType: CommandType.StoredProcedure);

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };
        }
        public async Task<ApiResponse<object>> UpdateUserAgendaAsync(UpdateUserAgendaRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@InsertAgendaIds", request.InsertAgendaIds);
            parameters.Add("@DeleteAgendaIds", request.DeleteAgendaIds);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 4000, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateUserAgenda", parameters, commandType: CommandType.StoredProcedure);

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")

            };
        }
        //public async Task<ApiResponse<List<ApprovedAgendaDto>>> GetApprovedAgendasByMeetingIdAsync(Guid meetingId)
        //{
        //    using var conn = _dbContext.CreateConnection();

        //    var parameters = new DynamicParameters();
        //    parameters.Add("@MeetingId", meetingId);
        //    parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
        //    parameters.Add("@Message", dbType: DbType.String, size: 4000, direction: ParameterDirection.Output);

        //    var agendas = (await conn.QueryAsync<ApprovedAgendaDto>(
        //        "dbo.stp_GetApprovedAgendaByMeetingIdForAccesss",
        //        parameters,
        //        commandType: CommandType.StoredProcedure
        //    )).ToList();

        //    return new ApiResponse<List<ApprovedAgendaDto>>
        //    {
        //        IsSuccess = parameters.Get<bool>("@IsSuccess"),
        //        Message = parameters.Get<string>("@Message"),
        //        Data = agendas
        //    };
        //}



    }
}
