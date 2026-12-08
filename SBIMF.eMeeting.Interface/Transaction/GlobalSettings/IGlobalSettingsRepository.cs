using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Transaction.GlobalSettings;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.Interface.Transaction.GlobalSettings
{
    public interface IGlobalSettingsRepository
    {
        Task<(bool IsSuccess, string Message, List<GlobalSettingsDTO> globalSettings)> GetAllGlobalSettings(Guid entityId);
        Task<(bool IsSuccess, string Message, GlobalSettingsDTO globalSettings)> GetGlobalSettingsById(Guid globalSettingId);
        Task<(bool IsSuccess, string Message)> UpdateGlobalSettings(UpdateGlobalSettingsDTO updateGlobalSettingsDTO);

        //Task<(bool IsSuccess, string Message)> InsertOrUpdateAttendanceAsync(InsertOrUpdateAttendanceDto dto);
    }
}
