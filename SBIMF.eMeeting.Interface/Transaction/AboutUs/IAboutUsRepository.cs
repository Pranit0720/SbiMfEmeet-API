using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;

namespace SBIMF.eMeeting.Interface.Transaction.AboutUs
{
    public interface IAboutUsRepository
    {
        Task<(bool IsSuccess, string Message, AboutUsDTO? AboutUs)> GetByEntityIdAsync(Guid entityId);
        Task<(bool IsSuccess, string Message)> InsertAsync(CreateAboutUsDto dto);
        Task<(bool IsSuccess, string Message)> UpdateAsync(UpdateAboutUsDto dto);
        Task<(bool IsSuccess, string Message)> DeleteAsync(int aboutUsId);
    }
}
