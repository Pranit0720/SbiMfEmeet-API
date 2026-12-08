using Azure.Core;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.Data.Persistence;
using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static SBIMF.eMeeting.DTO.Transaction.MasterAgenda.AgendaApprovalDto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.MasterAgenda
{
    public class AgendaRepository : IAgendaRepository
    {
        private readonly DbContext _dbContext;

        public AgendaRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string, Guid?>> InsertAgendaAsync(AgendaCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AgendaName", dto.AgendaName);
            parameters.Add("@AgendaNote", dto.AgendaNote);
            if (dto.ParentAgendaId == null)
            {
                parameters.Add("@ParentAgendaId", Guid.Empty);

            }
            else
            {
                parameters.Add("@ParentAgendaId", dto.ParentAgendaId);

            }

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

        public async Task<Tuple<bool, string, List<MasterAgendaDTO>?>> GetAllMasterAgendasAsync(MasterAgendaRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", dto.EntityId);
            //parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<MasterAgendaDTO>(
                "stp_GetAllMasterAgendaBaseOnEntityId",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<MasterAgendaDTO>?>(isSuccess, message, result);
        }
        public async Task<Tuple<bool, string, AgendaDetailsDto>?> GetAgendaDetailsByIdAsync(Guid agendaId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AgendaId", agendaId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var agenda = await conn.QueryFirstOrDefaultAsync<AgendaDetailsDto>(
                "stp_GetAgendaDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, AgendaDetailsDto?>(isSuccess, message, agenda);
        }

        public async Task<Tuple<bool, string, List<ApproveAgendaDTO>?>> GetAgendaDetailsByMeetingIdAndUserId(Guid meetingId, Guid UserId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@UserId", UserId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            var agendaList = (await conn.QueryAsync<ApproveAgendaDTO>(
        "stp_GetApprovedAgendaByMeetingIdAndAgendaType",
        parameters,
        commandType: CommandType.StoredProcedure)).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<ApproveAgendaDTO?>>(isSuccess, message, agendaList);
        }



        public async Task<Tuple<bool, string>> UpdateAgendaAsync(UpdateAgendaDto dto)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@AgendaId", dto.AgendaId);
            parameters.Add("@AgendaName", dto.AgendaName);
            parameters.Add("@AgendaNote", dto.AgendaNote);
            if (dto.ParentAgendaId == null)
            {
                parameters.Add("@ParentAgendaId", Guid.Empty);

            }
            else
            {
                parameters.Add("@ParentAgendaId", dto.ParentAgendaId);
            }
            parameters.Add("@UploadedAgendaNote", dto.UploadedAgendaNote);
            parameters.Add("@IsPublished", dto.IsPublished);
            parameters.Add("@PublishedBy", Guid.Empty);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@AgendaChecker", Guid.Empty);
            parameters.Add("@DeletedAgenda", dto.DeletedAgenda);
            parameters.Add("@FileName", dto.FileName);
            parameters.Add("@DeletedPdf", dto.DeletedPdf);
            parameters.Add("@AgendaKey", dto.AgendaKey);
            parameters.Add("@Classification", dto.Classification);
            parameters.Add("@EncryptionKey", dto.EncryptionKey);
            parameters.Add("@AgendaNumber", dto.AgendaNumber);
            parameters.Add("@FileUploadOn", dto.FileUploadOn);
            parameters.Add("@AgendaType", dto.AgendaType);
            parameters.Add("@IsProtected", dto.IsProtected);
            parameters.Add("@Password", dto.Password);

            // OUTPUT parameters
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_UpdateAgendaDetailsNew", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }


        public async Task<Tuple<bool, string>> DeleteMasterAgendaAsync(DeleteMasterAgendaRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@AgendaId", request.AgendaId, DbType.Guid);
            parameters.Add("@DeletedBy", request.DeletedBy, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_DeleteAgendaDetailsById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");


            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<AgendaTitleDto>>> GetAllAgendaTitlesByEntityAsync(AgendaRequestTitleDto dto)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@ForumId", dto.ForumId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<AgendaTitleDto>(
                "stp_GetAllAgendaTitlesByEntity",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();
            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<AgendaTitleDto?>>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string, List<MeetingAgendaDto>>> GetAllMeetingAgendaByUserEntityAsync(MeetingAgendaRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", dto.UserId);
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<MeetingAgendaDto>(
                "stp_GetMeetingAndAgendaByUserAccess",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();
            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");
            return new Tuple<bool, string, List<MeetingAgendaDto?>>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string, List<SubAgendaDto>>> GetSubAgendaByParentIdAsync(Guid parentAgendaId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ParentAgendaId", parentAgendaId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<SubAgendaDto>(
                "stp_GetSubAgendaByAgendaId",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<SubAgendaDto>?>(isSuccess, message, result);


        }

        public async Task<Tuple<bool, string, List<GetAgendaDto>>> GetAgendaByMeetingIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<GetAgendaDto>(
                "stp_GetAgendaByMeetingId",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<GetAgendaDto>?>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string>> UpdateAgendaOrderAsync(UpdateAgendaOrderRequest request)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@AgendaIds", request.AgendaIds);
            parameters.Add("@AgendaOrders", request.AgendaOrders);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateAgendaOrder",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<AgendaApprovalDto>>> GetAgendaByMeetingIdToPublishAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<AgendaApprovalDto>(
                "stp_GetAgendaByMeetingIdToPublish",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();
            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<AgendaApprovalDto>?>(isSuccess, message, result);
        }

        public async Task<Tuple<bool, string>> PublishAgendaAsync(PublishAgendasRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();


            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@AgendaIds", request.AgendaIds);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_PublishAgenda",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> UpdateAgendaCheckerAsync(UpdateAgendaCheckerRequestDto dto)
        {

            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CheckerId", dto.CheckerId);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@AgendaIds", dto.AgendaIds); // comma-separated string
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_UpdateAgendaChecker",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);

        }

        public async Task<Tuple<bool, string, List<AgendaByMeetingAndCheckerResponseDto>?>> GetAgendaByMeetingIdAndCheckerAsync(GetAgendaByMeetingIdAndCheckerRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@CheckerId", request.CheckerId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<AgendaByMeetingAndCheckerResponseDto>(
                "stp_GetAgendaByMeetingIdAndChecker",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string, List<AgendaByMeetingAndCheckerResponseDto>?>(isSuccess, message, result?.AsList());
        }


    }

}








