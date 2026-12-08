using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.ATR
{
    public class ATRComponent
    {
        readonly private IATRRepository _atrRepository;
        readonly private CommonComponent _commonComponent ;
        public ATRComponent(IATRRepository atrRepository, CommonComponent commonComponent)
        {
            _atrRepository = atrRepository;
            _commonComponent = commonComponent;
        }

        public async Task<ApiResponse<List<AtrDTO>>> GetAllATRByMeetingIdAsync(Guid meetingId) 
        {

            var result = await _atrRepository.GetAllATRByMeetingIdAsync(meetingId);
            if (result.Data != null && result.Data.Any())
            {

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllATRByMeetingId);
            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(result.Data, skipFields);
            //_commonComponent.DecryptOnlyStringFields(result.Data);
            //return result;
            return new ApiResponse<List<AtrDTO>>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = resultEncryption

            };
            }
            return new ApiResponse<List<AtrDTO>>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = result.Data

            };
        }

        public async Task<ApiResponse<List<AtrReportResponseDto>>> GetAtrReportAsync(AtrReportRequestDto request)
        {

            var result = await _atrRepository.GetAtrReportAsync(request);
            if (result.Data != null && result.Data.Any())
            {

                var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAtrReport);
                var resultEncryption = _commonComponent.DecryptAllFieldsExcept(result.Data, skipFields);
                //_commonComponent.DecryptOnlyStringFields(result.Data);
                //return result;
                return new ApiResponse<List<AtrReportResponseDto>>
                {
                    IsSuccess = result.IsSuccess,
                    Message = result.Message,
                    Data = resultEncryption

                };
            }
            return new ApiResponse<List<AtrReportResponseDto>>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = result.Data

            };
        }


        public async Task<ApiResponse<ATRDetailDTO>> GetATRByIdAsync(Guid atrId)
        {
            var result = await _atrRepository.GetATRByIdAsync(atrId);
            return result;
        }
        public async Task<ApiResponse<Guid>> InsertATRDetailsAsync(ATRInsertRequestDto request)
        {

            return await _atrRepository.InsertATRDetailsAsync(request);
            
        }
        public async Task<ApiResponse<object>> UpdateATRAsync(ATRUpdateRequestDto request)
        {
            return await _atrRepository.UpdateATRDetailsAsync(request);
        }
        public async Task<ApiResponse<object>> DeleteATRAsync(ATRDeleteRequestDto request)
        {
            return await _atrRepository.DeleteATRDetailsByIdAsync(request);
        }
        public async Task<ApiResponse<List<ATRDto>>> GetATRByUserAndForumIdAsync(GetATRRequest request)
        {

            var result=  await _atrRepository.GetATRByUserAndForumIdAsync(request);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllATRByUserIdAndForumId);
            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(result.Data, skipFields);
            return result;
        }
        public async Task<ApiResponse<object>> UpdateATRDetailsAsync(UpdateATRRequest request)
        {
            return await _atrRepository.UpdateATRDetailsAsync(request);
        }


        public async Task<ApiResponse<List<ATRUserEmailDto>>> GetATRUserEmailsByEntityAsync(Guid entityId)
        {
            var result = await _atrRepository.GetATRUserEmailsByEntityAsync(entityId);
            if (result.Data != null && result.Data.Any())
            {

                var resultEncryption = _commonComponent.DecryptATRUserEmails(result.Data);
                return new ApiResponse<List<ATRUserEmailDto>>
                {
                    IsSuccess = result.IsSuccess,
                    Message = result.Message,
                    Data = resultEncryption

                };
            }
            return new ApiResponse<List<ATRUserEmailDto>>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = result.Data

            };
        }

    }
}
