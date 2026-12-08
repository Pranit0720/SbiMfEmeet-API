using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO;

namespace SBIMF.eMeeting.Interface.Transaction.BOD
{
    public interface IBODRepository
    {
        Task<IEnumerable<BODDTO>> GetAllKeyInfoAsync(Guid entityId);
        Task<Tuple<bool, string>> AddKeyInfoAsync(BODCreateRequestDTO request);

        Task<Tuple<bool, string>> DeleteKeyInfoAsync(Guid keyInformationId,Guid deletedBy);

        //Task<BODDTO> GetKeyInfoByIdAsync(Guid keyInformationId);
        Task<(bool IsSuccess, string Message, BODDTO Data)> GetKeyInfoByIdAsync(Guid keyInformationId);
        Task<Tuple<bool, string>> UpdateKeyInfoAsync(BODUpdateRequestDTO request);

    }
}
