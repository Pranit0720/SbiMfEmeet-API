using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.Interface.IpadApi.Notes;

namespace SBIMF.eMeeting.Data.Persistence.IpadApi.Notes
{
    public class NotesRepository : INotesRepository
    {
        private readonly DbContext _dbContext;
        public NotesRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

       
        public async Task<ApiResponse<List<NotesDTO>>> GetNotesByUserId(Guid userId)
{
    using var conn = _dbContext.CreateConnection();

    var parameters = new DynamicParameters();
    parameters.Add("@UserId", userId, DbType.Guid);
    parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
    parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

    var result = await conn.QueryAsync<NotesDTO>(
        "stp_GetNotesByUserWCF",
        parameters,
        commandType: CommandType.StoredProcedure
    );

    bool isSuccess = parameters.Get<bool>("@IsSuccess");
    string message = parameters.Get<string>("@Message");

    return new ApiResponse<List<NotesDTO>>
    {
        IsSuccess = isSuccess,
        Message = message,
        Data = result.ToList()
    };
}
        public async Task<Tuple<bool, string>> DeleteNotes(Guid serverId, Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ServerId", serverId);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeleteNotes",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }


    }
}
