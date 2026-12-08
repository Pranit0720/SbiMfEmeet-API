using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.IpadApi.Noting
{
    public class NotingDTO
    {
        public int NotingId { get; set; }
        public Guid? AgendaId { get; set; }
        public Guid? MeetingId { get; set; }
        public int? PageNumber { get; set; }
        public string? NotingText { get; set; }
        public bool? IsHistory { get; set; }
        public string? LineColor { get; set; }
        public decimal? LineWidth { get; set; }
        public decimal? LineAlpha { get; set; }
        public string? Path { get; set; }
        public int? NotingNumber { get; set; }
        public bool? IsUploaded { get; set; }
        public bool? IsDeleted { get; set; }
        public Guid? NotingRemoteId { get; set; }
        public Guid? UserId { get; set; }
        public string? NotingViewTag { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool? IsActive { get; set; }
    }
    public class NotingDeleteDTO
    {
        public Guid NotingRemoteId { get; set; }
        public Guid DeletedBy { get; set; }
    }

    public class NotingDetailsDTO
    {
        public int NotingId { get; set; }
        public Guid AgendaId { get; set; }
        public Guid MeetingId { get; set; }
        public int PageNumber { get; set; }
        public string NotingText { get; set; }
        public bool IsHistory { get; set; }
        public string LineColor { get; set; }
        public decimal LineWidth { get; set; }
        public decimal LineAlpha { get; set; }
        public string Path { get; set; }
        public int NotingNumber { get; set; }
        public bool IsUploaded { get; set; }
        public bool IsDeleted { get; set; }
        public Guid NotingRemoteId { get; set; }
        public Guid UserId { get; set; }
        public string NotingViewTag { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

}
