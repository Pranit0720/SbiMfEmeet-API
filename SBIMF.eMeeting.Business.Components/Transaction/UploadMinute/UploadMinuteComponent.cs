using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Interface.Transaction.Meeting;

namespace SBIMF.eMeeting.Business.Components.Transaction.UploadMinute
{
    public class UploadMinuteComponent
    {
        private readonly IUploadMinuteRepository _uploadMinuteRepository;
        private readonly CommonComponent _commoncomponent;

        public UploadMinuteComponent(IUploadMinuteRepository uploadMinuteRepository, CommonComponent commoncomponent)
        {
            _uploadMinuteRepository = uploadMinuteRepository;
            _commoncomponent = commoncomponent;
        }

        public async Task<ApiResponse<List<UploadMinuteDTO>>> GetAllUploadMinutesAsync()
        {
            var result= await _uploadMinuteRepository.GetAllUploadMinutesAsync();
            //_commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }
        public async Task<ApiResponse<UploadMinuteAccessDto>> GetUploadMinutesById(Guid uploadMinutesId)
        {
            // Call repository to get data from DB via stored procedure
            var result = await _uploadMinuteRepository.GetUploadMinutesById(uploadMinutesId);
            _commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }
        public async Task<ApiResponse<UploadMinuteDto>> GetUploadMinutesByMeetingId(Guid meetingId)
        {
            // Call repository to get data from DB via stored procedure
            var result = await _uploadMinuteRepository.GetMinutesByMeetingId(meetingId);
            if (result.Data != null)
            {
                var fileName = _commoncomponent.DecryptText(result.Data.UploadFile);
                var encryptionKey = _commoncomponent.DecryptText(result.Data.EncryptionKey);
                result.Data.UploadFile = fileName;
                result.Data.EncryptionKey = encryptionKey;
            }
            return result;
        }
        public async Task<ApiResponse<object>> InsertUploadMinuteAsync(UploadMinuteInsertDto dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);
            var result= await _uploadMinuteRepository.InsertUploadMinuteAsync(dto);
            return result;
        }
        public async Task<ApiResponse<object>> UpdateUploadMinuteAsync(UploadMinuteUpdateDto dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);
            var result = await _uploadMinuteRepository.UpdateUploadMinuteAsync(dto);
            return result;
        }
        public async Task<ApiResponse<object>> DeleteUploadMinuteAsync(UploadMinuteDeleteDto dto)
        {
            return await _uploadMinuteRepository.DeleteUploadMinuteAsync(dto);
        }
        public async Task<ApiResponse<List<MeetingUploadDto>>> GetMeetingsForUploadMinutesAsync(Guid forumId)
        {
            var result= await _uploadMinuteRepository.GetMeetingsForUploadMinutesAsync(forumId);
            _commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }
        public async Task<ApiResponse<List<UploadMinuteAccessDto>>> GetUploadMinutesByUserAccessAsync(Guid userId, Guid entityId)
        {
            var result = await _uploadMinuteRepository.GetUploadMinutesByUserAccessAsync(userId, entityId);
            _commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }

    }
}
