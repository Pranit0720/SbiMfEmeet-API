using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Email;
using SBIMF.eMeeting.Interface.Transaction.Circular;
using SBIMF.eMeeting.Interface.Transaction.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.email
{
    public class EmailHistoryComponent
    {
        private readonly IEmailHistoryRepository _emailRepository;
        private readonly CommonComponent _commoncomponent;

        public EmailHistoryComponent(IEmailHistoryRepository emailRepository, CommonComponent commoncomponent)
        {
            _emailRepository = emailRepository;
            _commoncomponent = commoncomponent;
        }

        public async Task<ApiResponse<object>> InsertEmailHistory(EmailHistoryRequest request)
        {
            return await _emailRepository.InsertEmailHistoryAsync(request);
        }
        public async Task<ApiResponse<List<EmailHistoryResponse>>> GetEmailHistoryAsync(Guid meetingId)
        {
            var result= await _emailRepository.GetEmailHistoryAsync(meetingId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetEmailHistory);
            var data = _commoncomponent.DecryptAllFieldsExcept(result.Data, skipFields);
            return new ApiResponse<List<EmailHistoryResponse>>
            {
                IsSuccess=result.IsSuccess,
                Message=result.Message,
                Data=data

            };
        }
    }
}
