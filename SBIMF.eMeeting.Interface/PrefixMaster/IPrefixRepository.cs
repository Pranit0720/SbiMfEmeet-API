using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.PrefixMaster;

namespace SBIMF.eMeeting.Interface.PrefixMaster
{
   public interface IPrefixRepository
    {
        Task<IEnumerable<PrefixDTO>> GetAllPrefixesAsync();
    }
}
