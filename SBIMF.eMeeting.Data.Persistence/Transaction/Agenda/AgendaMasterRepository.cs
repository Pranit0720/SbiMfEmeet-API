using Dapper;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.Agenda;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.Agenda
{
    public class AgendaMasterRepository : IAgendaMasterRepository
    {
        private readonly DbContext _dbContext;

        public AgendaMasterRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResponse<List<ApprovedAgendaDto>>> GetApprovedAgendasByMeetingIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 4000, direction: ParameterDirection.Output);

            var agendas = (await conn.QueryAsync<ApprovedAgendaDto>(
                "dbo.stp_GetApprovedAgendaByMeetingIdForAccesss",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return new ApiResponse<List<ApprovedAgendaDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = agendas
            };
        }


        /*Not in used right now */
        public async Task<Tuple<bool, string, Guid?>> InsertAgendaAsync(AgendaMasterCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AgendaName", dto.AgendaName);
            parameters.Add("@AgendaNote", dto.AgendaNote);
            parameters.Add("@ParentAgendaId", Guid.Empty);
            parameters.Add("@UploadedAgendaNote", dto.UploadedAgendaNote);
            parameters.Add("@IsPublished", false);
            parameters.Add("@PublishedBy", Guid.Empty);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@MeetingId", dto.MeetingId);
            parameters.Add("@AgendaChecker", Guid.Empty);
            parameters.Add("@PdfName", dto.PdfName);
            parameters.Add("@MasterEntity", dto.MasterEntity);
            parameters.Add("@AgendaKey", dto.AgendaKey);
            parameters.Add("@Classification", dto.Classification);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);
            parameters.Add("@AgendaNumber", dto.AgendaNumber);
            parameters.Add("@FileUploadOn", dto.FileUploadOn);
            parameters.Add("@AgendaType", dto.AgendaType);
            parameters.Add("@isProtected", dto.IsProtected);
            parameters.Add("@Password", dto.Password);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            // NOTE: SP already inserts AgendaId internally. If you want to return AgendaId,
            // modify SP to OUTPUT @AgendaId. Assuming it is handled.
            // For now, set placeholder output
            Guid? agendaId = null;

            await conn.ExecuteAsync(
                "stp_InsertAgendaDetailsNew",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, Guid?>(isSuccess, message, agendaId);
        }


    }
}
