using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Interface.Transaction.BOD;
using SBIMF.eMeeting.Business.Components.Common;

namespace SBIMF.eMeeting.Business.Components.Transaction.BOD
{
    public class BODComponent
    {
        private readonly IBODRepository _bodRepository;
        private readonly CommonComponent _commonComponent;

        public BODComponent(IBODRepository bodRepository, CommonComponent commonComponent)
        {
            _bodRepository = bodRepository;
            _commonComponent = commonComponent;
        }

        public async Task<Tuple<bool, string, List<BODDTO>?>> GetAllKeyInfoAsync(Guid entityId)
        {
            var data = await _bodRepository.GetAllKeyInfoAsync(entityId);

            if (data == null || !data.Any())
                return new Tuple<bool, string, List<BODDTO>?>(false, "No records found.", null);

            // Business logic: only active records
            var activeRecords = data.Where(d => d.IsActive).ToList();

            // Decrypt string fields if needed
            var decryptedData = _commonComponent.DecryptOnlyStringFields(activeRecords);

            return new Tuple<bool, string, List<BODDTO>?>(true, "Records retrieved successfully.", decryptedData);
        }

        public async Task<Tuple<bool, string>> AddKeyInfoAsync(BODCreateRequestDTO request)
        {
            // Encrypt text fields if required
            _commonComponent.EncryptOnlyStringFields(request);

            var result = await _bodRepository.AddKeyInfoAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> DeleteKeyInfoAsync(BODDeleteRequestDTO request)
        {
            if (request.KeyInformationId == Guid.Empty)
                return Tuple.Create(false, "Invalid KeyInformationId.");

            // Pass KeyInformationId and DeletedBy to repository
            var result = await _bodRepository.DeleteKeyInfoAsync(request.KeyInformationId, request.DeletedBy);

            return Tuple.Create(result.Item1, result.Item2);
        }



        public async Task<Tuple<bool, string>> UpdateKeyInfoAsync(BODUpdateRequestDTO request)
        {
            if (request.KeyInformationId == Guid.Empty)
                return new Tuple<bool, string>(false, "Invalid KeyInformationId.");
            _commonComponent.EncryptOnlyStringFields(request);
            var result = await _bodRepository.UpdateKeyInfoAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string, BODDTO>> GetKeyInfoByIdAsync(Guid KeyInformationId)
        {
            var data = await _bodRepository.GetKeyInfoByIdAsync(KeyInformationId);

            if (data.Data != null)
             _commonComponent.DecryptOnlyStringFields(data.Data);
                

            return new Tuple<bool, string, BODDTO>(data.IsSuccess, data.Message, data.Data);
            

            // Decrypt string fields if needed

        }
    }
}
