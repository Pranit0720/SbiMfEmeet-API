using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.Transaction.PolicyMaster;

namespace SBIMF.eMeeting.Interface.Transaction.PolicyMaster
{
    public interface IPolicyMasterRepository
    {
        Task<ApiResponse<List<PolicyMasterDto>>> GetAllPolicyMaster(Guid entityId, int pageSize = 10, int pageIndex = 0);
        Task<Tuple<bool, string>> AddPolicyMasterAsync(PolicyMasterCreateDto dto);
        Task<Tuple<bool, string>> UpdatePolicyMasterAsync(PolicyMasterUpdateDto dto);
        Task<Tuple<bool, string>> DeletePolicyMasterAsync(Guid policyMasterId, Guid deletedBy);
        Task<(bool IsSuccess, string Message, PolicyMasterDto? policyMasterDto)> GetPolicyMasterByIdAsync(Guid policyMasterId);
    }
}
