using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Master.ForumAccessRight
{
    public class ForumAccessRightDTO
    {
    }
    public class UserForumDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
    }
    public class InsertUserForumDto
    {
        public string UserIds { get; set; }
        public string AccessRights { get; set; }
        public Guid CreatedBy { get; set; }


    }

    public class ForumAccessDto
    {
        public Guid UserForumId { get; set; }
        public Guid UserId { get; set; }
        public Guid ForumId { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdateBy { get; set; }
        public DateTime UpdateOn { get; set; }
        public string ForumName { get; set; }
        public string EntityName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Prefix { get; set; }
    }


    public class UpdateForumAccessRequestDto
    {
        public string? UserIds { get; set; }
        public string? AccessRights { get; set; }
        public string? InsertUserIds { get; set; }
        public string? InsertAcceessRights { get; set; }
        public string? DeleteUserIds { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid EntityId { get; set; }
    }

    public class DeleteUserForumRequest
    {
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public Guid DeletedBy { get; set; }
    }


}
