using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class AccessRightDTO
    {
        public Guid AccessRightId { get; set; }
        public Guid RollId { get; set; }
        public Guid UserId { get; set; }
        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }

        public string UserName { get; set; }
        public string EntityName { get; set; }
        public Guid EntityId { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public string Prefix { get; set; }

        public bool IsMaker { get; set; }
        public bool IsChecker { get; set; }
    }

    public class AccessRightInsertDto
    {
        [Required]
        public Guid RollId { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public Guid EntityId { get; set; }
        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public Guid CreatedBy { get; set; }
    }
    public class AccessRightUpdateDto
    {
        [Required]
        public Guid AccessRightId { get; set; }
        [Required]
        public Guid RollId { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public Guid EntityId { get; set; }

        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public Guid UpdatedBy { get; set; }
    }
    public class AccessRightDeleteDto
    {
        public Guid AccessRightId { get; set; }
        public Guid DeletedBy { get; set; }
    }

    public class UserForInsertAccessDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string PANNo { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        //public byte[] Photograph { get; set; }
        public string OfficeAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string DINNumber { get; set; }
        public string OfficePhone { get; set; }
        public string ResidencePhone { get; set; }
        public string Moblie { get; set; }
        public string EmailID1 { get; set; }
        public string EmailID2 { get; set; }
        public string SecretaryName { get; set; }
        public string SecretaryResidentalPhone { get; set; }
        public string SecretaryOfficePhone { get; set; }
        public string SecretaryMobile { get; set; }
        public string SecretaryEmailID1 { get; set; }
        public string SecretaryEmailID2 { get; set; }
        public Guid EntityId { get; set; }
        public string Designation { get; set; }
        public bool IsChecker { get; set; }
        public bool IsMaker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWeb { get; set; }
        public Guid UserChecker { get; set; }
        public string Prefix { get; set; }
    }

    public class AccessRightDetailsDto
    {
        public Guid AccessRightId { get; set; }
        public Guid UserId { get; set; }
        public Guid RollId { get; set; }
        public bool IsAdd { get; set; }
        public bool IsDelete { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsRead { get; set; }
        public string Prefix { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
    }
    public class DeleteAccessRightsRequest
    {
        public string AccessRightIds { get; set; }
        public Guid DeletedBy { get; set; }
    }
}
