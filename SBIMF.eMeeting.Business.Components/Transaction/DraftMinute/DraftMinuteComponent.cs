using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.DraftMinute;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.DraftMinute
{
    public class DraftMinuteComponent
    {
        private readonly IDraftMinuteRepository _draftMinuteRepository;
        private readonly CommonComponent _commoncomponent;

        public DraftMinuteComponent(CommonComponent commoncomponent, IDraftMinuteRepository draftMinuteRepository)
        {
            _commoncomponent = commoncomponent;
            _draftMinuteRepository = draftMinuteRepository;
        }

        public async Task<ApiResponse<List<DraftMinuteDTO>>> GetUploadMinutesByUserAccessAsync(Guid userId, Guid entityId)
        {
            var result = await _draftMinuteRepository.GetDraftMinuteByUserAccessAsync(userId, entityId);
            _commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }
        public async Task<ApiResponse<DraftMinuteDetailsDto>> GetDraftMinutesById(Guid draftMinutesId)
        {
            // Call repository to get data from DB via stored procedure
            var result = await _draftMinuteRepository.GetDraftMinutesById(draftMinutesId);
            _commoncomponent.DecryptOnlyStringFields(result.Data);
            return result;
        }
        public async Task<ApiResponse<object>> InsertDraftMinuteAsync(InsertDraftMinuteRequest dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);
            var result = await _draftMinuteRepository.InsertDraftMinuteAsync(dto);
            return result;
        }
        public async Task<ApiResponse<object>> UpdateDraftMinuteAsync(UpdateDraftMinuteRequest dto)
        {
            _commoncomponent.EncryptOnlyStringFields(dto);
            var result = await _draftMinuteRepository.UpdateDraftMinuteAsync(dto);
            return result;
        }
        public async Task<ApiResponse<object>> DeleteDraftMinuteAsync(DraftMinuteDeleteDto dto)
        {
            return await _draftMinuteRepository.DeleteDraftMinuteAsync(dto);
        }
    }
}
