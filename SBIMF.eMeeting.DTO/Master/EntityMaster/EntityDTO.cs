using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Master.EntityMaster
{
    public class EntityDTO
    {
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? EntityShortName { get; set; }
        public bool? IsEnable { get; set; }
        public string? EntityLogo { get; set; }
        public Guid? EntityChecker { get; set; }
        public string? IsApproved { get; set; }
        public Guid? ApproveBy { get; set; }
        public bool? IsActive { get; set; }
        public string? EntityMeeting { get; set; }
        public string? DeclineReason { get; set; }
        public string? EncryptionKey { get; set; }
    }



    public class EntityCreateRequestDTO
    {
        public string EntityName { get; set; }  
        public Guid CreatedBy { get; set; }
        public string? EntityShortName { get; set; }
        public string? EntityLogo { get; set; }
        public Guid? EntityChecker { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? EntityMeeting { get; set; }
        public string? DeclineReason { get; set; }
        public string? EncryptionKey { get; set; }
        public string? IsApproved { get; set; }  // Optional
    }



    public class EntityFormDto
    {
        public string EntityName { get; set; }
        public Guid CreatedBy { get; set; }
        public string? EntityShortName { get; set; }
        public string? EntityLogo { get; set; }
        public Guid? EntityChecker { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? EntityMeeting { get; set; }
        public string? DeclineReason { get; set; }
        public string? EncryptionKey { get; set; }
        public bool? IsApproved { get; set; } = false;
    }



    public class UpdateFormEntityDto
    {
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public Guid UpdatedBy { get; set; }
        public string EntityShortName { get; set; }
        public bool IsEnable { get; set; } = true;
        public string EntityLogo { get; set; } 
        public Guid? EntityChecker { get; set; }
        public string? EntityMeeting { get; set; }
        public bool SendToChecker { get; set; } = false;
        public string? EncryptionKey { get; set; }
    }


    public class UpdateEntityDto
    {
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public Guid UpdatedBy { get; set; }
        public string EntityShortName { get; set; }
        public bool IsEnable { get; set; } = false;
        public string? EntityLogo { get; set; }
        public Guid? EntityChecker { get; set; }
        public string? EntityMeeting { get; set; }
        public string? SendToChecker { get; set; }
        public string? EncryptionKey { get; set; }
    }

    public class DeleteEntityRequestDTO
    {
        public Guid EntityId { get; set; }
        public Guid DeletedBy { get; set; }
    }



}
