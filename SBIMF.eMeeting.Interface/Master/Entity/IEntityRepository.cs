using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface
{
    public interface IEntityRepository
    {
        Task<Tuple<bool, string, List<EntityDTO>?>> GetAllEntities();
        Task<Tuple<bool, string>> AddEntityAsync(EntityCreateRequestDTO dto);
        Task<(bool IsSuccess, string Message)> UpdateEntityAsync(UpdateEntityDto dto);
        Task<Tuple<bool, string>> DeleteEntityAsync(Guid entityId, Guid deletedBy);
        Task<(bool IsSuccess, string Message, EntityDTO? Entity)> GetEntityByIdAsync(Guid entityId);
        Task<Tuple<bool,string , string?>> GetEntityIdsByUserIdAsync(Guid userId);
    }

}
