using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.IpadApi.SharedNoting
{
    public class SharedNotingDTO
    {
        public int NotingId { get; set; }
        public Guid AgendaId { get; set; }
        public Guid MeetingId { get; set; }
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
        public Guid UserId { get; set; }
        public string? NotingViewTag { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
