using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Master.UserMaster
{
    public class UserDto
    {
        public Guid UserId { get; set; } // Assuming it's a unique identifier
        public string FirstName { get; set; }
        public string LastName { get; set; }
        // public string Email { get; set; } // Commented out as per your SQL
        public string UserName { get; set; }
        public string Password { get; set; }
        // public string ContactNo { get; set; } // Commented out
        public string PANNo { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string Photograph { get; set; }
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
        public bool IsLocked { get; set; }
    }

    
    public class UserCreateDto
    {
        [Required]
        public string FirstName { get; set; }   
        public string? LastName { get; set; }  
        //public string? EmailId { get; set; }
        [Required]
        public string UserName { get; set; }  
        [Required]
        public string Password { get; set; }  
        [Required]
        public string ConfirmPassword { get; set; }
        //public string? MoblieNo { get; set; }
        public string? PANNo { get; set; }  
        [Required]
        public Guid CreatedBy { get; set; }
        [Required]
        public Guid UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;

        // @EntityId VARCHAR(MAX) - treating as comma-separated string? If this should be multiple GUIDs, adjust accordingly.
        public string? EntityId { get; set; }

        public string? Photograph { get; set; }  
        public string? OfficeAddress { get; set; }  
        public string? ResidentialAddress { get; set; }  
        public string? DINNumber { get; set; }  
        public string? OfficePhone { get; set; }  
        public string? ResidencePhone { get; set; }  
        public string? Moblie { get; set; }  
        public string? EmailID1 { get; set; }  
        public string? EmailID2 { get; set; }  

        public string? SecretaryName { get; set; }  
        public string? SecretaryResidentalPhone { get; set; }  
        public string? SecretaryOfficePhone { get; set; }  
        public string? SecretaryMobile { get; set; }  
        public string? SecretaryEmailID1 { get; set; }  
        public string? SecretaryEmailID2 { get; set; }  

        public string? Designation { get; set; }  

     

        public bool IsMaker { get; set; }
        public bool IsChecker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWebApp { get; set; }

        public Guid? UserChecker { get; set; }
        public string? Prefix { get; set; }
        public bool? SendToChecker { get; set; }
        public bool? NotifyChecker { get; set; }
        public string? MiddleName { get; set; }
        public bool IsDirector { get; set; }

        // @ChairmanEntityId VARCHAR(MAX) - Assuming string, adjust if needed
        //public string? ChairmanEntityId { get; set; }
    }


    public class UserUpdateDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public Guid userId { get; set; }
        public string? LastName { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string ConfirmPassword { get; set; }
       
        public string? PANNo { get; set; }
       
        [Required]
        public Guid UpdatedBy { get; set; }

        // @EntityId VARCHAR(MAX) - treating as comma-separated string? If this should be multiple GUIDs, adjust accordingly.
        public string? EntityId { get; set; }
        public string? DeleteEntityId { get; set; }

        public string? Photograph { get; set; }
        public string? OfficeAddress { get; set; }
        public string? ResidentialAddress { get; set; }
        public string? DINNumber { get; set; }
        public string? OfficePhone { get; set; }
        public string? ResidencePhone { get; set; }
        public string? Moblie { get; set; }
        public string? EmailID1 { get; set; }
        public string? EmailID2 { get; set; }

        public string? SecretaryName { get; set; }
        public string? SecretaryResidentalPhone { get; set; }
        public string? SecretaryOfficePhone { get; set; }
        public string? SecretaryMobile { get; set; }
        public string? SecretaryEmailID1 { get; set; }
        public string? SecretaryEmailID2 { get; set; }

        public string? Designation { get; set; }



        public bool IsMaker { get; set; }
        public bool IsChecker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWebApp { get; set; }

        public Guid? UserChecker { get; set; }
        public string? Prefix { get; set; }
        public bool SendToChecker { get; set; }
        public bool? NotifyChecker { get; set; }
        public string? MiddleName { get; set; }
        public bool IsDirector { get; set; }

        // @ChairmanEntityId VARCHAR(MAX) - Assuming string, adjust if needed
        //public string? ChairmanEntityId { get; set; }
    }


    public class UserEntityDto
    {
        public Guid UserEntityId { get; set; }
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string EntityName { get; set; }
        public string EntityLogo { get; set; }
        public string EntityShortName { get; set; }
        public string EncryptionKey { get; set; }
    }
    public class UserGetById
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string? PANNo { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Photograph { get; set; }
        public string? OfficeAddress { get; set; }
        public string? ResidentialAddress { get; set; }
        public string? DINNumber { get; set; }
        public string? OfficePhone { get; set; }
        public string? ResidencePhone { get; set; }
        public string? Moblie { get; set; }
        public string? EmailID1 { get; set; }
        public string? EmailID2 { get; set; }
        public string? SecretaryName { get; set; }
        public string? SecretaryResidentalPhone { get; set; }
        public string? SecretaryOfficePhone { get; set; }
        public string? SecretaryMobile { get; set; }
        public string? SecretaryEmailID1 { get; set; }
        public string? SecretaryEmailID2 { get; set; }
        public string? EntityId { get; set; }
        public string? Designation { get; set; }
        public bool IsAuthorized { get; set; }
        public bool IsChecker { get; set; }
        public bool IsMaker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWeb { get; set; }
        public Guid? UserChecker { get; set; }
        public string Prefix { get; set; }

        public string MiddleName { get; set; }

        //public int SessionTimeOut { get; set; }
        public bool IsDirector { get; set; }
    }

    public class DeleteUsersRequest
    {
        public string UserIds { get; set; }    
        public Guid DeletedBy { get; set; }     
    }

    //  GET ALL USERS for validation 
    public class GetAllUsersDTO
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string PANNo { get; set; }
        public string OfficeAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string DINNumber { get; set; }
        public string OfficePhone { get; set; }
        public string ResidencePhone { get; set; }
        public string Moblie { get; set; }
        public string EmailID1 { get; set; }
        public string Prefix { get; set; }
    }

    public class AccessRightUserDTO
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ContactNo { get; set; }
        public string PANNo { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
        public string Photograph { get; set; }
        public string OfficeAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string DINNumber { get; set; }
        public string ResidencePhone { get; set; }
        public string OfficePhone { get; set; }
        public string Moblie { get; set; }
        public string EmailID1 { get; set; }
        public string SecretaryName { get; set; }
        public string SecretaryResidentalPhone { get; set; }
        public string EmailID2 { get; set; }
        public string SecretaryOfficePhone { get; set; }
        public string SecretaryMobile { get; set; }
        public string SecretaryEmailID1 { get; set; }
        public string SecretaryEmailID2 { get; set; }
        public Guid EntityId { get; set; }
        public string Designation { get; set; }
        public int? SecurityQuestionId { get; set; }
        public string Answer { get; set; }
        public bool IsChecker { get; set; }
        public bool IsMaker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWeb { get; set; }
        public string UserChecker { get; set; }
        public string Suffix { get; set; }
        public bool IsLocked { get; set; }
    }

    public class UserAccessDto
    {
        // AccessRight table
        public Guid AccessRightId { get; set; }
        public Guid RollId { get; set; }
        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }

        // User table
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        //public string Email { get; set; }
        //public string Password { get; set; }
        //public string ContactNo { get; set; }
        //public string PANNo { get; set; }
        //public string CreatedBy { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public string UpdatedBy { get; set; }
        //public DateTime? UpdatedOn { get; set; }
        //public bool IsActive { get; set; }
        //public string Photograph { get; set; }
        //public string OfficeAddress { get; set; }
        //public string ResidentialAddress { get; set; }
        //public string DINNumber { get; set; }
        //public string ResidencePhone { get; set; }
        //public string OfficePhone { get; set; }
        //public string Moblie { get; set; }
        //public string EmailID1 { get; set; }
        //public string SecretaryName { get; set; }
        //public string SecretaryResidentalPhone { get; set; }
        //public string EmailID2 { get; set; }
        //public string SecretaryOfficePhone { get; set; }
        //public string SecretaryMobile { get; set; }
        //public string SecretaryEmailID1 { get; set; }
        //public string SecretaryEmailID2 { get; set; }
        //public Guid UserEntityId { get; set; }
        //public string Designation { get; set; }
        //public int? SecurityQuestionId { get; set; }
        //public string Answer { get; set; }
        //public bool IsChecker { get; set; }
        //public bool IsMaker { get; set; }
        //public bool EnabledOnIpad { get; set; }
        //public bool EnabledOnWeb { get; set; }
        //public string UserChecker { get; set; }
        //public bool IsLocked { get; set; }

        // Entity table
        public Guid MainEntityId { get; set; }
        public string EntityName { get; set; }
    }

    public class UserForForumDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Prefix { get; set; }
    }





    public class UserByForumAceessDto
    {
        public Guid UserId { get; set; } 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string PANNo { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string Photograph { get; set; }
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
        public bool isDirector { get; set; }
        public bool IsLocked { get; set; }
    }

    public class UserEmailNotificationDto
    {
        public Guid UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? PANNo { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Photograph { get; set; }
        public string? OfficeAddress { get; set; }
        public string? ResidentialAddress { get; set; }
        public string? DINNumber { get; set; }
        public string? OfficePhone { get; set; }
        public string? ResidencePhone { get; set; }
        public string? Moblie { get; set; }
        public string? EmailID1 { get; set; }
        public string? EmailID2 { get; set; }
        public string? SecretaryName { get; set; }
        public string? SecretaryResidentalPhone { get; set; }
        public string? SecretaryOfficePhone { get; set; }
        public string? SecretaryMobile { get; set; }
        public string? SecretaryEmailID1 { get; set; }
        public string? SecretaryEmailID2 { get; set; }
        public Guid EntityId { get; set; }
        public string? Designation { get; set; }
        public bool IsChecker { get; set; }
        public bool IsMaker { get; set; }
        public bool EnabledOnIpad { get; set; }
        public bool EnabledOnWeb { get; set; }
        public Guid? UserChecker { get; set; }
        public string? Prefix { get; set; }
        public string? UdId { get; set; }
        public string? DeviceToken { get; set; }
        public string? MiddleName { get; set; }
        public bool IsLocked { get; set; }
    }


}
