using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.PhotoGallery
{
    public class PhotoGalleryDTO
    { 
        public Guid PhotoGalleryId { get; set; }
        public string Description { get; set; }
        public string? Photograph {  get; set; }
        public bool IsActive { get; set; }
        public Guid ?EntityId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }

    }
    public class PhotoGalleryCreateRequestDTO
    {
        public Guid PhotoGalleryId { get; set; }
        public string? Description { get; set; }
        public string? Photograph { get; set; }
        public bool? IsActive { get; set; }
        public Guid? EntityId { get; set; }
        public Guid CreatedBy { get; set; }

    }
    public class PhotoGalleryUpdateDTO
    {
        public Guid PhotoGalleryId { get; set; }
        public string? Description { get; set; }
        public string? Photograph { get; set; }
        public bool? IsActive { get; set; }
        public Guid? EntityId { get; set; }
        public Guid UpdatedBy {  get; set; }
    }
    public class  PhotoGalleryDeleteRequestDTO
    {
        public Guid PhotoGalleryId { get; set; }
        public Guid DeletedBy { get; set; }
    }
}
