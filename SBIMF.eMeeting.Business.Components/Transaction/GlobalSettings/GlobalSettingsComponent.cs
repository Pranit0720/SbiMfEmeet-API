using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.GlobalSettings;
using SBIMF.eMeeting.Interface.Transaction.GlobalSettings;

namespace SBIMF.eMeeting.Business.Components.Transaction.GlobalSettings
{
    public class GlobalSettingsComponent
    {
        private readonly IGlobalSettingsRepository _globalSettingsRepository;
        private readonly CommonComponent _commonComponent;
        public GlobalSettingsComponent(IGlobalSettingsRepository globalSettingsRepository,CommonComponent commonComponent)
        {
            _globalSettingsRepository = globalSettingsRepository;
            _commonComponent = commonComponent;
        }
        public async Task<(bool IsSuccess, string Message, List<GlobalSettingsDTO> globalSettings)> GetAllGlobalSettings(Guid entityId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().getallskipFieldGlobalSetting);
            var result = await _globalSettingsRepository.GetAllGlobalSettings(entityId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.globalSettings, skipFields);

            return (result.IsSuccess, result.Message, data);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateGlobalSettings(UpdateGlobalSettingsDTO updateGlobalSettingsDTO)
        {
            
            //var data = _commonComponent.EncryptOnlyStringFields(updateGlobalSettingsDTO);
            var result = await _globalSettingsRepository.UpdateGlobalSettings(updateGlobalSettingsDTO);
            return (result.IsSuccess, result.Message);
        }

        public async Task<(bool IsSuccess, string Message, GlobalSettingsDTO globalSettings)> GetGlobalSettingsById(Guid globalSettingId)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().getallskipFieldGlobalSetting);
           
            var result = await _globalSettingsRepository.GetGlobalSettingsById(globalSettingId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.globalSettings, skipFields);

            return (result.IsSuccess, result.Message, data);
        }
    }
}
