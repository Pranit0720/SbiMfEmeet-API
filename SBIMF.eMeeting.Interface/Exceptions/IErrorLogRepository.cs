using SBIMF.eMeeting.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Exceptions
{
    public interface IErrorLogRepository
    {
        Task<Tuple<bool,string>> AddAsync(ErrorLogDto log);
    }
}
    