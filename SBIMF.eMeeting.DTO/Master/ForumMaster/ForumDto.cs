using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Master.ForumMaster
{
    public class ForumFormDto
    {
        [Required]
        public string ForumName { get; set; }
        public Guid EntityID { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? ForumShortName { get; set; }
        public Guid? ForumChecker { get; set; }
        //public bool? IsEnable { get; set; } = false;
        public string? MembersInfo { get; set; }
        public bool? SendToChecker { get; set; } = false;
    }

   
    public class ForumCreateRequestDTO
    {
        [Required]
        public string ForumName { get; set; }
        public Guid EntityID { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public string ForumShortName { get; set; }
        public Guid? ForumChecker { get; set; }
        public bool IsEnable { get; set; }
        public string? MembersInfo { get; set; }
        public string? SendToChecker { get; set; }
    }






    public class GetForumByUserAccessRequestDto
    {
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
    }

    public class ForumAccessResponseDto
    {
        public Guid ForumId { get; set; }
        public string EntityName { get; set; }
        public string ForumShortName { get; set; }
        public string IsApproved { get; set; }
        public Guid ForumChecker { get; set; }
        public Guid EntityId { get; set; }
        public string ForumName { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool IsEnable { get; set; }
        public string MembersInfo { get; set; }
        public bool IsActive { get; set; }
        public int ForumOrder { get; set; }
    }
    
    // forum by id
    public class ForumDetailsResponseDto
    {
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public Guid EntityId { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string ForumShortName { get; set; }
        public Guid ForumChecker { get; set; }
        public string EntityName { get; set; }
        public bool IsEnable { get; set; }
        public string MembersInfo { get; set; }
    }


    public class ForumUpdateFormDto
    {
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public Guid EntityID { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? ForumShortName { get; set; }
        public Guid? ForumChecker { get; set; }
        public string? MembersInfo { get; set; }
        public bool? SendToChecker { get; set; } 
    }
    public class ForumUpdateRequestDto
    {
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public Guid EntityID { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? ForumShortName { get; set; }
        public Guid? ForumChecker { get; set; }
        public bool? IsEnable { get; set; }
        public string? MembersInfo { get; set; }
        public string? SendToChecker { get; set; }
    }
    public class ForumDetailsDTO
    {
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public Guid EntityId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string EntityName { get; set; }
        public string ForumShortName { get; set; }
        public string ForumChecker { get; set; }
        public bool IsEnable { get; set; }
        public string MembersInfo { get; set; }
    }

    public class DeleteForumDTO
    {
        public Guid ForumId { get; set; }
        public Guid DeletedBY { get; set; }
    }
    public class DeleteSeletedForumsRequestDTO
    {
        public string ForumIds { get; set; }  // e.g. "101,102,103"
        public Guid DeletedBy { get; set; }
    }


    public class GetForumRequestDTO
    {
        public Guid forumId { get; set; }
    }


}
