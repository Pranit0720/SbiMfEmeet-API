using Pipelines.Sockets.Unofficial.Arenas;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.DTO.IpadApi.SharedNoting;
using SBIMF.eMeeting.Interface.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Interface.IpadApi.SharedNoting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.IpadApi.SharedComponent
{
    public class SharedNotingComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly ISharedNotingRepository _sharedNotingRepository;
        public SharedNotingComponent(CommonComponent commonComponent, ISharedNotingRepository sharedNotingRepository)
        {
            _commonComponent = commonComponent;
            _sharedNotingRepository = sharedNotingRepository;
        }
        public async Task<Tuple<bool, string, List<SharedNotingDTO>?>> GetSharedNotingByUserId(Guid userId)
        {
            // Call repository (this executes your SP and gets IsSuccess + Message)
            var response = await _sharedNotingRepository.GetSharedNotingByUserId(userId);

            // If stored procedure failed
            if (!response.IsSuccess)
                return new Tuple<bool, string, List<SharedNotingDTO>?>(false, response.Message, null);

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetSharedNotingByUserId);

            //_commonComponent.EncryptOnlyStringFields(request);
           

                var resultEncryption = _commonComponent.DecryptAllFieldsExcept(response.Data, skipFields);
                // Even if data is empty, it's still success — just return the SP message
                return new Tuple<bool, string, List<SharedNotingDTO>?>(true, response.Message, resultEncryption);
          

        }
    }
}
