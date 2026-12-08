using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SBIMF.eMeeting.DTO.Transaction.AgendaACK;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;
using SBIMF.eMeeting.Interface.Transaction.AgendaACK;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.AgendaACK
{
    public class AgendaACKRepository :  IAgendaACKRepository
    {
        private readonly DbContext _dbContext;
        public AgendaACKRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string, List<AgendaACKDTO>?>> GetAllAcknowledgement(Guid meetingId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Meeting", meetingId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var acknowledgements = (await conn.QueryAsync<AgendaACKDTO>(
                "stp_GetPublishHistoryByMeeting",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message, acknowledgements);
        }
    }
}
