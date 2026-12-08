using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using SBIMF.eMeeting.Interface.Transaction.PhotoGallery;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Business.Components.Transaction.PhotoGallery
{
    public class PhotoGalleryComponent
    {
        private readonly CommonComponent _commoncomponent;
        private readonly IPhotoGalleryRepository _photoGalleryRepository;
        public PhotoGalleryComponent(CommonComponent commonComponent,IPhotoGalleryRepository photoGalleryRepository)
        {
            _photoGalleryRepository = photoGalleryRepository;
            _commoncomponent = commonComponent;
        }
        public async Task<Tuple<bool, string, List<PhotoGalleryDTO>?>> GetAllPhotoGallery(Guid entityId)
        {
            var result = await _photoGalleryRepository.GetAllPhotoGallery(entityId);


            if (result == null || !result.Any())
                return new Tuple<bool, string, List<PhotoGalleryDTO>?>(false, "No records found.", null);

            // Business logic: only active records
            var activeRecords = result.Where(d => d.IsActive).ToList();

            // Decrypt string fields if needed
            var decryptedData = _commoncomponent.DecryptOnlyStringFields(activeRecords);

            return new Tuple<bool, string, List<PhotoGalleryDTO>?>(true, "Records retrieved successfully.", decryptedData);
        }
        public async Task<(bool IsSuccess, string Message, PhotoGalleryDTO? photoGalleryDTO)> GetPhotoGalleryByIdAsync(Guid photoGalleryId)
        {
            var result = await _photoGalleryRepository.GetPhotoGalleryByIdAsync(photoGalleryId);

            if (!result.IsSuccess || result.photoGalleryDTO == null)
            {
                return (false, result.Message, null);
            }

            var decryptedEntity = _commoncomponent.DecryptOnlyStringFields(new List<PhotoGalleryDTO> { result.photoGalleryDTO }).FirstOrDefault();

            return (true, result.Message, decryptedEntity);
        }

        public async Task<Tuple<bool, string>> DeletePhotoGalleryAsync( PhotoGalleryDeleteRequestDTO request)
        {
            if (request.PhotoGalleryId == Guid.Empty)
                return Tuple.Create(false, "Invalid KeyInformationId.");

            // Pass KeyInformationId and DeletedBy to repository
            var result = await _photoGalleryRepository.DeletePhotoGalleryAsync(request.PhotoGalleryId, request.DeletedBy);

            return Tuple.Create(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> UpdatePhotoGalleryAsync(PhotoGalleryUpdateDTO updateDto)
        {
            if (updateDto.PhotoGalleryId == Guid.Empty)
                return new Tuple<bool, string>(false, "Invalid KeyInformationId.");
            _commoncomponent.EncryptOnlyStringFields(updateDto);
            var result = await _photoGalleryRepository.UpdatePhotoGalleryAsync(updateDto);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> AddPhotoGalleryAsync(PhotoGalleryCreateRequestDTO addDto)
        {

            // Encrypt text fields if required
            _commoncomponent.EncryptOnlyStringFields(addDto);

            var result = await _photoGalleryRepository.AddPhotoGalleryAsync(addDto);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }
    }
}
