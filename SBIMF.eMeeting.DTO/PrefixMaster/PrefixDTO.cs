using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.PrefixMaster
{
    public class PrefixDTO
    {
        public Guid PrefixId { get; set; }
        public string PrefixValue { get; set; } = string.Empty;
    }
}
