using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.DTO.IpadApi.Noting;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;
using SBIMF.eMeeting.Interface.IpadApi.Notes;
using SBIMF.eMeeting.Interface.IpadApi.Noting;
using SBIMF.eMeeting.Interface.IpadApi.SharedNoting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.IpadApi.Noting
{
    public class NotingComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly INotingRepository _notingRepository;
        public NotingComponent(CommonComponent commonComponent,INotingRepository notingRepository)
        {
            _commonComponent = commonComponent;
            _notingRepository = notingRepository;
        }
        public async Task<Tuple<bool, string>> DeleteNoting(NotingDeleteDTO request)
        {
            if (request.NotingRemoteId == Guid.Empty)
                return Tuple.Create(false, "Invalid NotingRemoteId.");

            var result = await _notingRepository.DeleteNoting(request.NotingRemoteId, request.DeletedBy);

            return Tuple.Create(result.Item1, result.Item2);
        }


        public async Task<ApiResponse<List<NotingDetailsDTO>>> GetNotingByUserIdAndMeetinId(Guid userId,Guid meetingId)
        {
            // Call repository (this executes your SP and gets IsSuccess + Message)
            var response = await _notingRepository.GetNotingsByMeeting(userId, meetingId);

            // If stored procedure failed
            if (!response.IsSuccess)
                return response;

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetNotingsByMeeting);

            //_commonComponent.EncryptOnlyStringFields(request);


            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(response.Data, skipFields);
            // Even if data is empty, it's still success — just return the SP message
            return new ApiResponse<List<NotingDetailsDTO>>
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                Data = resultEncryption
            };


        }
    }
}
