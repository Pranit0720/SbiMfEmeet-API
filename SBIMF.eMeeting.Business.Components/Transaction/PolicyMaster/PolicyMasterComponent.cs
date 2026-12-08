using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.PolicyMaster;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.PolicyMaster;

namespace SBIMF.eMeeting.Business.Components.Transaction.PolicyMaster
{
    public class PolicyMasterComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly IPolicyMasterRepository _policyMasterRepository;

        public PolicyMasterComponent(CommonComponent commonComponent, IPolicyMasterRepository policyMasterRepository)
        {
            _commonComponent = commonComponent;
            _policyMasterRepository = policyMasterRepository;
        }

        public async Task<ApiResponse<List<PolicyMasterDto>>> GetAllPolicyMasterAsync(Guid entityId, int pageSize = 10, int pageIndex = 0)
        {
            return await _policyMasterRepository.GetAllPolicyMaster(entityId, pageSize, pageIndex);
        }



        public async Task<(bool IsSuccess, string Message, PolicyMasterDto? PolicyMaster)> GetPolicyMasterByIdAsync(Guid policyMasterId)
        {
            var result = await _policyMasterRepository.GetPolicyMasterByIdAsync(policyMasterId);

            if (!result.IsSuccess || result.policyMasterDto == null)
            {
                return (false, result.Message, null);
            }

            return (true, result.Message, result.policyMasterDto);
        }

        public async Task<Tuple<bool, string>> UpdatePolicyMasterAsync(PolicyMasterUpdateDto updateDto)
        {
            if (updateDto.PolicyId == Guid.Empty)
                return Tuple.Create(false, "Invalid PolicyId.");

            var result = await _policyMasterRepository.UpdatePolicyMasterAsync(updateDto);

            return Tuple.Create(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> AddPolicyMasterAsync(PolicyMasterCreateDto addDto)
        {
            var result = await _policyMasterRepository.AddPolicyMasterAsync(addDto);

            return Tuple.Create(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> DeletePolicyMasterAsync(PolicyMasterDeleteDto request)
        {
            if (request.PolicyId == Guid.Empty)
                return Tuple.Create(false, "Invalid PolicyId.");

            var result = await _policyMasterRepository.DeletePolicyMasterAsync(request.PolicyId, request.DeletedBy);

            return Tuple.Create(result.Item1, result.Item2);
        }

    }
}
