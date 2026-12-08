using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Email
{
    public interface IEmailHistoryRepository
    {
        Task<ApiResponse<object>> InsertEmailHistoryAsync(EmailHistoryRequest request);
        Task<ApiResponse<List<EmailHistoryResponse>>> GetEmailHistoryAsync(Guid meetingId);
    }
}
