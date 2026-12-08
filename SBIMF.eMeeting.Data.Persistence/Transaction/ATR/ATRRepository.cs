using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Data.Persistence
{
    public class ATRRepository: IATRRepository
    {
        private readonly DbContext _dbContext;

        public ATRRepository(DbContext dbContext)
        {
            _dbContext = dbContext;


        }


        public async Task<ApiResponse<List<AtrDTO>>> GetAllATRByMeetingIdAsync(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<AtrDTO>(
                "[dbo].[stp_GetAllATRByMeetingId]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<AtrDTO>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result

            };
        }

        public async Task<ApiResponse<List<AtrReportResponseDto>>> GetAtrReportAsync(AtrReportRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();


            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", request.ForumId);
            parameters.Add("@StartDate", new DateTime(1978, 1, 1));
            parameters.Add("@EndDate", new DateTime(1978, 1, 1));
            parameters.Add("@Status", request.Status); // optional: pass "True" or "False" if needed
            parameters.Add("@PageIndex", 1);
            parameters.Add("@PageSize", 10);
            parameters.Add("@EntityId", request.EntityId);
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 4000, direction: ParameterDirection.Output);

            var result = await conn.QueryMultipleAsync(
                "[dbo].[stp_GetATRReport]",
                parameters,
                commandType: CommandType.StoredProcedure);

            var reports = (await result.ReadAsync<AtrReportResponseDto>()).ToList();
  

            var isSuccess = parameters.Get<bool>("@IsSuccess");
            var message = parameters.Get<string>("@Message");



            //return (reports, totalRecords);

            return new ApiResponse<List<AtrReportResponseDto>>
            {
                IsSuccess = isSuccess,
                Message = message,
                Data = reports

            };
        }
        public async Task<ApiResponse<ATRDetailDTO>> GetATRByIdAsync(Guid atrID)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ATRId", atrID);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<ATRDetailDTO>(
                "[dbo].[stp_GetATRById]",
                parameters,
                commandType: CommandType.StoredProcedure)).FirstOrDefault();

            return new ApiResponse<ATRDetailDTO>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result
            };
        }

        

        public async Task<ApiResponse<Guid>> InsertATRDetailsAsync(ATRInsertRequestDto request)

        {
            using var conn = _dbContext.CreateConnection();
            var parameters = new DynamicParameters();

            var atrId = Guid.NewGuid(); // Same as in the SP logic

            parameters.Add("@ActionDescription", request.ActionDescription);
            parameters.Add("@AssignedTo", request.AssignedTo);
            parameters.Add("@DueDate", request.DueDate);
            parameters.Add("@ActionTakenDescription", request.ActionTakenDescription);
            parameters.Add("@Status", request.Status);
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@AgendaId", request.AgendaId);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@ReportingAuthority", request.ReportingAuthority);
            parameters.Add("@AtrTitle", request.AtrTitle);
            parameters.Add("@AssignedUsers", request.AssignedUsers);
            parameters.Add("@UserList", request.UserList);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // The SP returns a SELECT with inserted Id
            var result = await conn.QueryFirstOrDefaultAsync<Guid>(
                "[dbo].[stp_InsertATRDetails]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<Guid>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = (Guid)result
            };
        }

        public async Task<ApiResponse<object>> UpdateATRDetailsAsync(ATRUpdateRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ATRId", request.ATRId);
            parameters.Add("@ActionDescription", request.ActionDescription);
            parameters.Add("@AssignedTo", request.AssignedTo);
            parameters.Add("@DueDate", request.DueDate);
            parameters.Add("@ActionTakenDescription", request.ActionTakenDescription);
            parameters.Add("@Status", request.Status);
            parameters.Add("@MeetingId", request.MeetingId);
            parameters.Add("@AgendaId", request.AgendaId);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@ReportingAuthority", request.ReportingAuthority);
            parameters.Add("@AgendaTitle", request.AgendaTitle);
            parameters.Add("@UserList", request.UserList);
            parameters.Add("@users", request.Users);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_UpdateATRDetailsById]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }
        public async Task<ApiResponse<object>> DeleteATRDetailsByIdAsync(ATRDeleteRequestDto request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ATRId", request.ATRId);
            parameters.Add("@DeletedBy", request.DeletedBy);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_DeleteATRDetailsById]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }

        public async Task<ApiResponse<List<ATRDto>>> GetATRByUserAndForumIdAsync(GetATRRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ForumId", request.ForumId);
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Status", request.Status);
            parameters.Add("@PageIndex", request.PageIndex);
            parameters.Add("@PageSize", request.PageSize);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // QueryAsync returns IEnumerable<ATRDto> directly
            var data = (await conn.QueryAsync<ATRDto>(
                "[dbo].[stp_GetATRByUserAndForumId]",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            var response = new ApiResponse<List<ATRDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = data,
            };

            return response;
        }


        public async Task<ApiResponse<object>> UpdateATRDetailsAsync(UpdateATRRequest request)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ActionTakenDescription", request.ActionTakenDescription);
            parameters.Add("@UpdatedBy", request.UpdatedBy);
            parameters.Add("@ATRId", request.ATRId);
            parameters.Add("@AtrUpload", request.AtrUpload);
            parameters.Add("@AtrPdfFileName", request.AtrPdfFileName);//save pdf name means guid + .pdf
            parameters.Add("@PdfFileName", request.PdfFileName); // showing name
            parameters.Add("@deletedFiles", request.DeletedFiles);

            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "[dbo].[stp_UpdateMyATRDetailsById]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<object>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message")
            };
        }


        public async Task<ApiResponse<List<ATRUserEmailDto>>> GetATRUserEmailsByEntityAsync(Guid entityId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var result = (await conn.QueryAsync<ATRUserEmailDto>(
                "[dbo].[sp_GetATRUserEmailsByEntity]",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return new ApiResponse<List<ATRUserEmailDto>>
            {
                IsSuccess = parameters.Get<bool>("@IsSuccess"),
                Message = parameters.Get<string>("@Message"),
                Data = result
            };
        }

    }
}
