using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;

namespace SBIMF.eMeeting.Interface.Transaction.PhotoGallery
{
    public interface IPhotoGalleryRepository
    {
        Task<IEnumerable<PhotoGalleryDTO>> GetAllPhotoGallery(Guid entityId);
        Task<Tuple<bool, string>> AddPhotoGalleryAsync(PhotoGalleryCreateRequestDTO dto);
        Task<Tuple<bool, string >> UpdatePhotoGalleryAsync(PhotoGalleryUpdateDTO dto);
        Task<Tuple<bool, string>> DeletePhotoGalleryAsync(Guid photoGalleryId, Guid deletedBy);
        Task<(bool IsSuccess, string Message, PhotoGalleryDTO? photoGalleryDTO)> GetPhotoGalleryByIdAsync(Guid photoGalleryId);
        //Task<Tuple<bool, string, string?>> GetEntityIdsByUserIdAsync(Guid userId);
    }
}
